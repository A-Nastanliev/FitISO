using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;
using FitISO.Maui.Services;
using Microsoft.Data.Sqlite;
using System.ComponentModel;

namespace FitISO.Maui.ViewModels
{
    public partial class BackupSettingsViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        bool isBusy;

        public bool IsNotBusy => !IsBusy;

        public DateTime? LastBackupUtc => backupService.LastBackupUtc;

        [ObservableProperty]
        bool autoSaveEnabled;

        readonly BackupService backupService;
        readonly AutoBackupService autoBackupService;

        public BackupSettingsViewModel(BackupService backupService, AutoBackupService autoBackupService)
        {
            this.backupService = backupService;
            this.autoBackupService = autoBackupService;

            this.backupService.PropertyChanged += BackupService_PropertyChanged;

            autoSaveEnabled = autoBackupService.AutoSaveEnabled;
        }

        void BackupService_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(BackupService.LastBackupUtc))
                OnPropertyChanged(nameof(LastBackupUtc));
        }

        partial void OnAutoSaveEnabledChanged(bool value) => autoBackupService.AutoSaveEnabled = value;

        [RelayCommand]
        private async Task ExportDatabaseAsync()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                if (!backupService.TryPrepareDatabase(out var dbPath))
                {
                    await Shell.Current.DisplayAlertAsync("Export failed", "No database file was found.", "OK");
                    return;
                }

                using var stream = File.OpenRead(dbPath);
                var result = await FileSaver.Default.SaveAsync(backupService.CreateFileName(), stream, CancellationToken.None);

                if (result.IsSuccessful)
                {
                    backupService.RecordBackup();

                    _ = Toast.Make("Database exported").Show();
                }
                else if (result.Exception is not null and not OperationCanceledException)
                {
                    await Shell.Current.DisplayAlertAsync("Export failed", result.Exception.Message, "OK");
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                await Shell.Current.DisplayAlertAsync("Export failed", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ImportDatabaseAsync()
        {
            if (IsBusy)
                return;

            var confirmed = await Shell.Current.DisplayAlertAsync(
                "Import database",
                "This will replace all current data with the selected backup. Continue?",
                "Continue",
                "Cancel");

            if (!confirmed)
                return;

            try
            {
                var pickResult = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Select a FitISO backup file"
                });

                if (pickResult is null)
                    return;

                IsBusy = true;

                var dbPath = App.DatabasePath;

                SqliteConnection.ClearAllPools();

                foreach (var suffix in new[] { "-wal", "-shm" })
                {
                    var sidecarPath = dbPath + suffix;
                    if (File.Exists(sidecarPath))
                        File.Delete(sidecarPath);
                }

                await using (var sourceStream = await pickResult.OpenReadAsync())
                await using (var destinationStream = File.Create(dbPath))
                {
                    await sourceStream.CopyToAsync(destinationStream);
                }

                backupService.ResetLastBackup();

                _ = Toast.Make("Database imported").Show();
                WeakReferenceMessenger.Default.Send(new DbImportedMessage());
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Import failed", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}