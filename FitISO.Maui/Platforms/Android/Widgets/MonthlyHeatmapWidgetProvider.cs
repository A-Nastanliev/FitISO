using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Views;
using Android.Widget;
using FitISO.Maui.Rendering;
using FitISO.Maui.Services;
using FitISO.Maui.Services.Widgets;
using FitISO.Services;
using SkiaSharp;
using System.Text.Json;

namespace FitISO.Maui.Platforms.Android
{
    [BroadcastReceiver(Label = "Monthly Heatmap", Exported = false)]
    [IntentFilter(new[] { AppWidgetManager.ActionAppwidgetUpdate, WidgetTheme.ActionThemeChanged })]
    [MetaData(AppWidgetManager.MetaDataAppwidgetProvider, Resource = "@xml/monthly_heatmap_widget_provider")]
    public class MonthlyHeatmapWidgetProvider : AppWidgetProvider
    {
        public const string ActionRefresh = "com.fitiso.maui.widget.MONTHLY_HEATMAP_REFRESH";

        public override void OnReceive(Context? context, Intent? intent)
        {
            base.OnReceive(context, intent);

            if (context is null || (intent?.Action != ActionRefresh && intent?.Action != WidgetTheme.ActionThemeChanged))
                return;

            var manager = AppWidgetManager.GetInstance(context);
            var ids = manager.GetAppWidgetIds(new ComponentName(context, Java.Lang.Class.FromType(typeof(MonthlyHeatmapWidgetProvider))));
            OnUpdate(context, manager, ids);
        }

        public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
        {
            if (context is null || appWidgetManager is null || appWidgetIds is null || appWidgetIds.Length == 0)
                return;

            _ = UpdateAllAsync(context, appWidgetManager, appWidgetIds);
        }

        static async Task UpdateAllAsync(Context context, AppWidgetManager appWidgetManager, int[] appWidgetIds)
        {
            await EnsureCacheIsForCurrentMonthAsync();

            foreach (var widgetId in appWidgetIds)
                UpdateWidget(context, appWidgetManager, widgetId);
        }

        static async Task EnsureCacheIsForCurrentMonthAsync()
        {
            var now = DateTime.Now;
            var prefs = global::Android.App.Application.Context.GetSharedPreferences(
                MonthlyHeatmapService.PrefsName, FileCreationMode.Private);

            var cachedYear = prefs?.GetInt(MonthlyHeatmapService.CachedYearKey, 0) ?? 0;
            var cachedMonth = prefs?.GetInt(MonthlyHeatmapService.CachedMonthKey, 0) ?? 0;

            if (cachedYear == now.Year && cachedMonth == now.Month)
                return;

            var service = IPlatformApplication.Current?.Services.GetService<MonthlyHeatmapService>();
            if (service is not null)
            {
                await service.RebuildCacheForCurrentMonthAsync();
                return;
            }

            var workoutService = IPlatformApplication.Current?.Services.GetService<WorkoutService>();
            if (workoutService is null) return;

            var days = await workoutService.GetWorkoutDaysInMonthAsync(now.Year, now.Month)
                       ?? new HashSet<int>();

            var heatmapSettingsService = IPlatformApplication.Current?.Services.GetService<HeatmapSettingsService>();
            var weekStartsOnMonday = heatmapSettingsService?.WeekStartsOnMonday
                ?? prefs?.GetBoolean(MonthlyHeatmapService.CachedWeekStartsOnMondayKey, true) ?? true;
            var gitHubStyle = heatmapSettingsService?.GitHubStyle
                ?? prefs?.GetBoolean(MonthlyHeatmapService.CachedGitHubStyleKey, false) ?? false;

            using var editor = prefs!.Edit();
            editor!.PutInt(MonthlyHeatmapService.CachedYearKey, now.Year);
            editor!.PutInt(MonthlyHeatmapService.CachedMonthKey, now.Month);
            editor!.PutString(MonthlyHeatmapService.CachedDaysKey, JsonSerializer.Serialize(days));
            editor!.PutBoolean(MonthlyHeatmapService.CachedWeekStartsOnMondayKey, weekStartsOnMonday);
            editor!.PutBoolean(MonthlyHeatmapService.CachedGitHubStyleKey, gitHubStyle);
            editor!.Apply();
        }

        static void UpdateWidget(Context context, AppWidgetManager appWidgetManager, int widgetId)
        {
            var views = new RemoteViews(context.PackageName, Resource.Layout.monthly_heatmap_widget_layout);

            var cachePrefs = context.GetSharedPreferences(MonthlyHeatmapService.PrefsName, FileCreationMode.Private);
            var year = cachePrefs?.GetInt(MonthlyHeatmapService.CachedYearKey, 0) ?? 0;
            var month = cachePrefs?.GetInt(MonthlyHeatmapService.CachedMonthKey, 0) ?? 0;
            var daysJson = cachePrefs?.GetString(MonthlyHeatmapService.CachedDaysKey, null);
            var weekStartsOnMonday = cachePrefs?.GetBoolean(MonthlyHeatmapService.CachedWeekStartsOnMondayKey, true) ?? true;
            var useGitHubStyleLayout = cachePrefs?.GetBoolean(MonthlyHeatmapService.CachedGitHubStyleKey, false) ?? false;
            var weekStartDay = weekStartsOnMonday ? DayOfWeek.Monday : DayOfWeek.Sunday;

            var themePrefs = WidgetTheme.Prefs(context);
            var backgroundArgb = WidgetTheme.BackgroundColor(context, themePrefs);
            views.ApplyTint(Resource.Id.widget_root, backgroundArgb);

            HashSet<int> workoutDays;
            try
            {
                workoutDays = string.IsNullOrEmpty(daysJson)
                    ? new HashSet<int>()
                    : JsonSerializer.Deserialize<HashSet<int>>(daysJson) ?? new HashSet<int>();
            }
            catch
            {
                workoutDays = new HashSet<int>();
            }

            var now = DateTime.Now;
            var isCurrentMonth = year == now.Year && month == now.Month;

            if (!isCurrentMonth || year == 0)
            {
                year = now.Year;
                month = now.Month;
                workoutDays = new HashSet<int>();
            }

            var daysInMonth = DateTime.DaysInMonth(year, month);
            var firstDayOfWeek = new DateTime(year, month, 1).DayOfWeek;
            var today = (year == now.Year && month == now.Month) ? now.Day : daysInMonth;

            var density = context.Resources!.DisplayMetrics!.Density;
            const int WidgetWidthDp = 250;
            const int WidgetHeightDp = 130;
            var w = (int)(WidgetWidthDp * density);
            var h = (int)(WidgetHeightDp * density);

            var workoutColor = WidgetTheme.ToSkColor(WidgetTheme.AccentColor(context, themePrefs));
            var restColor = WidgetTheme.ToSkColor(WidgetTheme.RestColor(context, themePrefs));
            var futureColor = WidgetTheme.ToSkColor(WidgetTheme.FutureColor(context, themePrefs));

            using var skBitmap = HeatmapChartDrawer.Draw(
                workoutDays, today, daysInMonth, firstDayOfWeek, weekStartDay, useGitHubStyleLayout,
                workoutColor, restColor, futureColor, w, h);
            using var image = SKImage.FromBitmap(skBitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            using var stream = data.AsStream();
            using var androidBitmap = global::Android.Graphics.BitmapFactory.DecodeStream(stream);

            views.SetImageViewBitmap(Resource.Id.widget_heatmap, androidBitmap);
            appWidgetManager.UpdateAppWidget(widgetId, views);
        }
    }
}