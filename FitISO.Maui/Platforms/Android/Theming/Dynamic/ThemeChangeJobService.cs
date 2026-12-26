using Android.App;
using Android.App.Job;
using Android.Content;
using Android.Provider;
using FitISO.Maui.Services;

namespace FitISO.Maui.Platforms.Android
{
    [Service(Permission = "android.permission.BIND_JOB_SERVICE", Exported = false)]
    public class ThemeChangeJobService : JobService
    {
        const int JobId = 7301;

        public static void Schedule(Context context, bool replace = false)
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(31))
                return;

            var scheduler = (JobScheduler)context.GetSystemService(Context.JobSchedulerService)!;
            if (!replace && scheduler.GetPendingJob(JobId) is not null)
                return;

            var component = new ComponentName(context, Java.Lang.Class.FromType(typeof(ThemeChangeJobService)));
            var uri = Settings.Secure.GetUriFor("theme_customization_overlay_packages")!;

            var job = new JobInfo.Builder(JobId, component)
                .AddTriggerContentUri(new JobInfo.TriggerContentUri(uri, default))!
                .SetTriggerContentUpdateDelay(1000)!
                .SetTriggerContentMaxDelay(5000)!
                .Build()!;

            scheduler.Schedule(job);
        }

        public override bool OnStartJob(JobParameters? @params)
        {
            AccentThemeService.RefreshDynamicColorsFromSystem(ApplicationContext!);
            Schedule(ApplicationContext!, replace: true); 
            return false;
        }

        public override bool OnStopJob(JobParameters? @params) => false;
    }
}