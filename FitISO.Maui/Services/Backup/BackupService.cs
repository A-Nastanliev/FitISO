using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Data.Sqlite;
using System.Globalization;
#if ANDROID
using Android.Content;
using Android.OS;
using Android.Provider;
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
    }
}
