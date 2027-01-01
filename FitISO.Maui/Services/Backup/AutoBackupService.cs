using CommunityToolkit.Maui.Alerts;
#if ANDROID
using Android.Content;
using Android.Provider;
#endif
using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;
using System.Diagnostics;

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

        public async void Receive(WorkoutFinishedMessage message)
        {
            if (!AutoSaveEnabled)
                return;

            try
            {
                var saved = false;
#if ANDROID
                saved = await Task.Run(async () =>
                {
                    if (!backupService.TryPrepareDatabase(out var dbPath))
                        return false;

                    var resolver = global::Android.App.Application.Context.ContentResolver;
                    if (resolver is null)
                        return false;

                    var values = new ContentValues();
                    values.Put(MediaStore.IMediaColumns.DisplayName, backupService.CreateFileName());
                    values.Put(MediaStore.IMediaColumns.MimeType, "application/octet-stream");
                    values.Put(MediaStore.IMediaColumns.RelativePath, global::Android.OS.Environment.DirectoryDownloads);

                    var collection = MediaStore.Downloads.GetContentUri(MediaStore.VolumeExternalPrimary);
                    var itemUri = resolver.Insert(collection!, values);
                    if (itemUri is null)
                        return false;

                    await using var outputStream = resolver.OpenOutputStream(itemUri);
                    if (outputStream is null)
                        return false;

                    await using var inputStream = File.OpenRead(dbPath);
                    await inputStream.CopyToAsync(outputStream);
                    return true;
                });
#endif
                if (!saved)
                    return;

                backupService.RecordBackup();

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    _ = Toast.Make("Backup auto-saved").Show();
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Auto backup failed: {ex}");
            }
        }
    }
}