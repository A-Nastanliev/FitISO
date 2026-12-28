using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;

namespace FitISO.Maui.Services.Backup
{
    public class AutoBackupService : IRecipient<WorkoutFinishedMessage>
    {
        const string AutoSaveEnabledKey = "auto_save_enabled";

        readonly BackupService backupService;

        public bool AutoSaveEnabled
        {
            get => Preferences.Default.Get(AutoSaveEnabledKey, false);
            set => Preferences.Default.Set(AutoSaveEnabledKey, value);
        }

        public AutoBackupService(BackupService backupService)
        {
            this.backupService = backupService;
            WeakReferenceMessenger.Default.Register(this);
        }

        public void Receive(WorkoutFinishedMessage message)
        {
            if (!AutoSaveEnabled)
                return;

            _ = RunAutoBackupAsync();
        }

        async Task RunAutoBackupAsync()
        {
            if (!await backupService.SaveToDownloadsAsync())
                return;

            backupService.RecordBackup();

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                _ = Toast.Make("Backup auto-saved").Show();
            });
        }
    }
}