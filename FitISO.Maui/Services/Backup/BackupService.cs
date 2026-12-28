using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Data.Sqlite;
using System.Globalization;
#if ANDROID
using Android.Content;
using Android.OS;
using Android.Provider;
using AndroidUri = Android.Net.Uri;
#endif

namespace FitISO.Maui.Services.Backup
{
    public class BackupService : ObservableObject
    {
        const string LastBackupUtcKey = "last_export_utc";

        public DateTime? LastBackupUtc
        {
            get
            {
                var saved = Preferences.Default.Get(LastBackupUtcKey, string.Empty);
                return string.IsNullOrEmpty(saved)
                    ? null
                    : DateTime.Parse(saved, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            }
        }

        public void RecordBackup()
        {
            Preferences.Default.Set(LastBackupUtcKey, DateTime.UtcNow.ToString("O"));
            OnPropertyChanged(nameof(LastBackupUtc));
        }

        public void ResetLastBackup()
        {
            Preferences.Default.Remove(LastBackupUtcKey);
            OnPropertyChanged(nameof(LastBackupUtc));
        }

        public string CreateFileName() => $"fitiso_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db3";

        public bool TryPrepareDatabase(out string dbPath)
        {
            dbPath = App.DatabasePath;
            if (!File.Exists(dbPath))
                return false;

            SqliteConnection.ClearAllPools();
            return true;
        }

        public Task<bool> SaveToDownloadsAsync()
        {
#if ANDROID
            return Task.Run(async () =>
            {
                try
                {
                    if (!TryPrepareDatabase(out var dbPath))
                        return false;

                    return await SaveToAndroidDownloadsAsync(dbPath, CreateFileName());
                }
                catch
                {
                    return false;
                }
            });
#else
            return Task.FromResult(false);
#endif
        }

#if ANDROID
        static async Task<bool> SaveToAndroidDownloadsAsync(string sourceDbPath, string fileName)
        {
            var context = global::Android.App.Application.Context;
            var resolver = context.ContentResolver;
            if (resolver is null) return false;

            var values = new ContentValues();
            values.Put(MediaStore.IMediaColumns.DisplayName, fileName);
            values.Put(MediaStore.IMediaColumns.MimeType, "application/octet-stream");

            AndroidUri collection;

            if (OperatingSystem.IsAndroidVersionAtLeast(29))
            {
                values.Put(MediaStore.IMediaColumns.RelativePath, global::Android.OS.Environment.DirectoryDownloads);
                collection = MediaStore.Downloads.GetContentUri(MediaStore.VolumeExternalPrimary);
            }
            else
            {
                var downloadsDir = global::Android.OS.Environment.GetExternalStoragePublicDirectory(
                    global::Android.OS.Environment.DirectoryDownloads);
                values.Put(MediaStore.IMediaColumns.Data, Path.Combine(downloadsDir!.AbsolutePath, fileName));
                collection = MediaStore.Files.GetContentUri("external");
            }

            var itemUri = resolver.Insert(collection!, values);
            if (itemUri is null) return false;

            await using var outputStream = resolver.OpenOutputStream(itemUri);
            if (outputStream is null) return false;

            await using var inputStream = File.OpenRead(sourceDbPath);
            await inputStream.CopyToAsync(outputStream);

            return true;
        }
#endif
    }
}
