using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Media;
using FitISO.Data;
using FitISO.Maui.Services;
using FitISO.Maui.Services.Partner;
using FitISO.Maui.Services.Backup;
using FitISO.Maui.Services.Voice;
using FitISO.Maui.Services.Widgets;
using FitISO.Maui.ViewModels;
using FitISO.Maui.Views;
using FitISO.Services;
using FitISO.Sharing.Session;
using FitISO.Sharing.Transport;
using LiveChartsCore.SkiaSharpView.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using Syncfusion.Maui.Toolkit.Hosting;
#if ANDROID
using FitISO.Maui.Platforms.Android;
#endif

namespace FitISO.Maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseSkiaSharp()
                .UseLiveCharts()
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseProgressRing()
                .UseNaluLayouts()
                .ConfigureSyncfusionToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Round.otf", "MaterialRound");
                });

            var dbPath = App.DatabasePath;

            builder.Services.AddDbContextFactory<FitDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            builder.Services.AddSingleton<ExerciseService>();
            builder.Services.AddSingleton<SetService>();
            builder.Services.AddSingleton<WorkoutExerciseService>();
            builder.Services.AddSingleton<WorkoutService>();

            builder.Services.AddSingleton<ExerciseCollection>();
            builder.Services.AddSingleton<ExercisePageViewModel>();

            builder.Services.AddTransient<AddExercisePopupPage>();
            builder.Services.AddTransient<AddExercisePopupViewModel>();

            builder.Services.AddTransient<ExerciseDetailsPopupPage>();
            builder.Services.AddTransient<ExerciseDetailsPopupViewModel>();

            builder.Services.AddSingleton<AccentThemeSettingsViewModel>();
            builder.Services.AddSingleton<BackupSettingsViewModel>();
            builder.Services.AddSingleton<HeatmapSettingsViewModel>();
            builder.Services.AddSingleton<WorkoutSettingsViewModel>();
            builder.Services.AddSingleton<VoiceLoggingSettingsViewModel>();

            builder.Services.AddTransient<WorkoutFormPage>();
            builder.Services.AddTransient<WorkoutFormViewModel>();

            builder.Services.AddSingleton<WorkoutTemplatesViewModel>();

            builder.Services.AddSingleton<ActiveWorkoutViewModel>();
            builder.Services.AddSingleton<IActiveWorkoutProvider>(sp => sp.GetRequiredService<ActiveWorkoutViewModel>());
            builder.Services.AddSingleton<VoiceLoggingViewModel>();
            builder.Services.AddSingleton<RestStopwatchViewModel>();

            builder.Services.AddTransient<SelectExercisePopupPage>();
            builder.Services.AddTransient<SelectExercisePopupViewModel>();

            builder.Services.AddSingleton<HistoryPageViewModel>();
            builder.Services.AddTransient<HeatmapViewModel>();

            builder.Services.AddSingleton<FavouriteExerciseService>();
            builder.Services.AddSingleton<LastWorkoutService>();
            builder.Services.AddSingleton<FavouriteWorkoutTemplateService>();
            builder.Services.AddSingleton<MonthlyHeatmapService>();
            builder.Services.AddSingleton<DatabaseImportService>();
            builder.Services.AddSingleton<BackupService>();
            builder.Services.AddSingleton<AutoBackupService>();
            builder.Services.AddSingleton<WorkoutSettingsService>();
            builder.Services.AddSingleton<AccentThemeService>();
            builder.Services.AddSingleton<RestStopwatchStateService>();
            builder.Services.AddSingleton<HeatmapSettingsService>();
            builder.Services.AddSingleton<VoiceLoggingSettingsService>();
            builder.Services.AddSingleton<VoiceRecognitionService>();

            builder.Services.AddSingleton<FlyoutHeaderViewModel>();

#if ANDROID
            builder.Services.AddSingleton<NearbyWorkoutTransport>();
            builder.Services.AddSingleton<IPairingTransport>(sp =>
            {
#if DEBUG
                if (DeviceInfo.DeviceType == DeviceType.Virtual)
                    return new FakePairingTransport();
#endif
                return sp.GetRequiredService<NearbyWorkoutTransport>();
            });
            builder.Services.AddSingleton<IWorkoutSessionTransport>(sp => sp.GetRequiredService<IPairingTransport>());
            builder.Services.AddSingleton<SnapshotVersionSource>();
            builder.Services.AddSingleton<PartnerSessionCoordinator>();
            builder.Services.AddSingleton<WorkoutSnapshotPublisher>();
            builder.Services.AddSingleton<TrainTogetherViewModel>();
            builder.Services.AddTransient<PartnerWorkoutPage>();
            builder.Services.AddSingleton<PartnerWorkoutViewModel>();

            AccentColors.Register(builder);
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif
            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<FitDbContext>>();
                using var db = factory.CreateDbContext();
                db.Database.Migrate();
            }

            app.Services.GetRequiredService<ActiveWorkoutViewModel>();
            app.Services.GetRequiredService<RestStopwatchViewModel>();
            app.Services.GetRequiredService<LastWorkoutService>();
            app.Services.GetRequiredService<MonthlyHeatmapService>();
            app.Services.GetRequiredService<AutoBackupService>();

#if ANDROID
            Microsoft.Maui.Handlers.ToolbarHandler.Mapper.AppendToMapping("NoInset", (handler, view) =>
            {
                handler.PlatformView.ContentInsetStartWithNavigation = 0;
                handler.PlatformView.SetContentInsetsAbsolute(0, 0);
            });

            app.Services.GetRequiredService<WorkoutSnapshotPublisher>();
#endif
            return app;
        }
    }
}
