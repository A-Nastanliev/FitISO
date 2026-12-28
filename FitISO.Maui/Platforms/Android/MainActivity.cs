using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Content.Res;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using AndroidX.Core.Content;
using FitISO.Maui.Platforms.Android;
using FitISO.Maui.ViewModels;
using FitISO.Maui.Views;
using System.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;
using FitISO.Maui.Services.Widgets;

namespace FitISO.Maui
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout |
        ConfigChanges.SmallestScreenSize | ConfigChanges.Density,
        SupportsPictureInPicture = true)]
    [MetaData("android.app.shortcuts", Resource = "@xml/shortcuts")]
    [IntentFilter(new[] { ActionOpenHistory }, Categories = new[] { Intent.CategoryDefault })]
    public class MainActivity : MauiAppCompatActivity
    {
        public const string ActionOpenHistory = "com.companyname.fitiso.maui.shortcut.OPEN_HISTORY";

        internal const string ActionPipToggleRest = "com.companyname.fitiso.maui.pip.TOGGLE_REST";
        internal const string ActionPipResetRest = "com.companyname.fitiso.maui.pip.RESET_REST";
        const int RequestCodeToggle = 9001;
        const int RequestCodeReset = 9002;
        const int RequestCodeNotifications = 4002;

        RestPipActionReceiver? pipReceiver;
        RestStopwatchViewModel? restStopwatch;
        IActiveWorkoutProvider? activeWorkout;

        protected override void AttachBaseContext(Context @base)
        {
            var configuration = new Configuration(@base.Resources.Configuration);
            configuration.FontScale = 1.0f;

            var context = @base.CreateConfigurationContext(configuration);
            base.AttachBaseContext(context);
        }

        protected override void OnCreate(Bundle? savedInstanceState)
        {
            AppShell.PendingRoute = Intent?.Action == ActionOpenHistory ? "history" : null;

            base.OnCreate(savedInstanceState);
            HandleWidgetIntent(Intent);

            restStopwatch = IPlatformApplication.Current?.Services.GetService<RestStopwatchViewModel>();

            if (OperatingSystem.IsAndroidVersionAtLeast(26))
            {
                pipReceiver = new RestPipActionReceiver(OnPipToggleRequested, OnPipResetRequested);
                var filter = new IntentFilter();
                filter.AddAction(ActionPipToggleRest);
                filter.AddAction(ActionPipResetRest);
                ContextCompat.RegisterReceiver(this, pipReceiver, filter, ContextCompat.ReceiverNotExported);
            }

            if (restStopwatch is not null)
                restStopwatch.PropertyChanged += RestStopwatch_PropertyChanged;

            activeWorkout = IPlatformApplication.Current?.Services.GetService<IActiveWorkoutProvider>();
            if (activeWorkout is not null)
            {
                activeWorkout.PropertyChanged += ActiveWorkout_PropertyChanged;
                if (activeWorkout.HasActiveWorkout)
                    RequestNotificationPermissionIfNeeded();
            }
        }

        protected override void OnDestroy()
        {
            if (activeWorkout is not null)
                activeWorkout.PropertyChanged -= ActiveWorkout_PropertyChanged;

            if (restStopwatch is not null)
                restStopwatch.PropertyChanged -= RestStopwatch_PropertyChanged;

            if (pipReceiver is not null)
                UnregisterReceiver(pipReceiver);

            base.OnDestroy();
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);

            if (intent?.Action == ActionOpenHistory)
            {
                intent.SetAction(Intent.ActionMain);
                _ = Shell.Current?.GoToAsync("//history");
            }

            HandleWidgetIntent(intent);
        }

        static void HandleWidgetIntent(Intent? intent)
        {
            if (intent?.Action != FavouriteWorkoutStartWidgetProvider.ActionStartWorkout)
                return;

            intent.SetAction(Intent.ActionMain);

            var service = IPlatformApplication.Current?.Services.GetService<FavouriteWorkoutTemplateService>();
            if (service is null)
                return;

            _ = service.TryStartFavouriteWorkoutAsync();
        }

        void ActiveWorkout_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IActiveWorkoutProvider.HasActiveWorkout) && activeWorkout?.HasActiveWorkout == true)
                RequestNotificationPermissionIfNeeded();
        }

        void RequestNotificationPermissionIfNeeded()
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(33)) return;
            if (CheckSelfPermission(global::Android.Manifest.Permission.PostNotifications) == Permission.Granted) return;

            RequestPermissions(new[] { global::Android.Manifest.Permission.PostNotifications }, RequestCodeNotifications);
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == RequestCodeNotifications)
                WorkoutNotificationManager.Instance?.Update();
        }

        protected override void OnUserLeaveHint()
        {
            base.OnUserLeaveHint();

            if (!OperatingSystem.IsAndroidVersionAtLeast(26)) return;
            if (Shell.Current?.CurrentPage is not ActiveWorkoutPage) return;
            if (restStopwatch?.StartTime is null) return;

            SendPipMode(true);

            if (!EnterPictureInPictureMode(BuildPipParams()))
                SendPipMode(false);
        }

        public override void OnPictureInPictureModeChanged(bool isInPictureInPictureMode, Configuration? newConfig)
        {
            base.OnPictureInPictureModeChanged(isInPictureInPictureMode, newConfig);
            SendPipMode(isInPictureInPictureMode);
        }

        static void SendPipMode(bool isInPipMode) =>
            WeakReferenceMessenger.Default.Send(new PipModeChangedMessage(isInPipMode));

        void RestStopwatch_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(26) || !IsInPictureInPictureMode) return;

            if (e.PropertyName is nameof(RestStopwatchViewModel.IsStopped) or nameof(RestStopwatchViewModel.StartTime))
                SetPictureInPictureParams(BuildPipParams());
        }

        PictureInPictureParams BuildPipParams()
        {
            var builder = new PictureInPictureParams.Builder()
                .SetAspectRatio(new global::Android.Util.Rational(2, 1));

            var actions = new List<RemoteAction>();

            if (restStopwatch?.IsStopped == true)
            {
                actions.Add(BuildAction(Resource.Drawable.ic_pip_resume, "Resume", ActionPipToggleRest, RequestCodeToggle));
                actions.Add(BuildAction(Resource.Drawable.ic_pip_reset, "Reset", ActionPipResetRest, RequestCodeReset));
            }
            else
            {
                actions.Add(BuildAction(Resource.Drawable.ic_pip_pause, "Stop", ActionPipToggleRest, RequestCodeToggle));
            }

            builder.SetActions(actions);
            return builder.Build();
        }

        RemoteAction BuildAction(int iconRes, string title, string action, int requestCode)
        {
            var icon = Icon.CreateWithResource(this, iconRes);
            var intent = new Intent(action).SetPackage(PackageName);
            var pendingIntent = PendingIntent.GetBroadcast(this, requestCode, intent,
                PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);
            return new RemoteAction(icon, title, title, pendingIntent!);
        }

        void OnPipToggleRequested()
        {
            if (restStopwatch is null) return;

            if (restStopwatch.IsStopped)
                restStopwatch.ResumeCommand.Execute(null);
            else
                restStopwatch.StopCommand.Execute(null);
        }

        void OnPipResetRequested() => restStopwatch?.RestartCommand.Execute(null);
    }
}