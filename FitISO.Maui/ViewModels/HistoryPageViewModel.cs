using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FitISO.Maui.Messages;
using FitISO.Maui.Models;
using FitISO.Maui.Rendering;
using FitISO.Maui.Services;
using FitISO.Services;

namespace FitISO.Maui.ViewModels
{
    public partial class HistoryPageViewModel : PagedCollectionViewModel<FitISO.Data.Models.Workout, Workout, int?>,
          IRecipient<WorkoutFinishedMessage>, IRecipient<ExerciseUpdatedMessage>, IRecipient<DbImportedMessage>
    {
        readonly WorkoutService workoutService;
        readonly IActiveWorkoutProvider activeWorkout;

        public HistoryPageViewModel(WorkoutService workoutService, IActiveWorkoutProvider activeWorkout)
        {
            this.workoutService = workoutService;
            this.activeWorkout = activeWorkout;
        }

        protected override int BatchSize => 6;

        protected override async Task<IReadOnlyList<FitISO.Data.Models.Workout>> FetchBatchAsync(int batchSize, int? cursor)
            => await workoutService.GetWorkoutsAsync(batchSize, cursor);

        protected override Workout Wrap(FitISO.Data.Models.Workout raw) => new Workout(raw);

        protected override int? GetCursor(Workout item) => item.Id;

        [RelayCommand]
        private Task ExportWorkoutImageAsync(Workout workout) =>
            ExportWorkoutAsync(workout, WorkoutImageBuilder.Build, "png", "Image saved");

        [RelayCommand]
        private Task ExportWorkoutPdfAsync(Workout workout) =>
            ExportWorkoutAsync(workout, WorkoutPdfBuilder.Build, "pdf", "PDF saved");

        async Task ExportWorkoutAsync(Workout workout, Action<Workout, Stream> build, string extension, string successMessage)
        {
            if (workout is null)
                return;

            try
            {
                using var stream = new MemoryStream();
                build(workout, stream);
                stream.Position = 0;

                var invalidChars = Path.GetInvalidFileNameChars();
                var safeWorkoutName = string.Concat(workout.Name.Split(invalidChars));
                var fileName = $"FitISO_{safeWorkoutName}_{workout.StartTime:yyyy_MM_dd}.{extension}";

                var result = await FileSaver.Default.SaveAsync("Download", fileName, stream, CancellationToken.None);

                if (result.IsSuccessful)
                {
                    _ = Toast.Make(successMessage).Show();
                }
                else if (result.Exception is not null && result.Exception is not OperationCanceledException)
                {
                    await Shell.Current.DisplayAlertAsync("Export failed", result.Exception.Message, "OK");
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Export failed", ex.Message, "OK");
            }
        }

        [RelayCommand]
        public async Task StartWorkout(Workout workout)
        {
            if (activeWorkout.HasActiveWorkout) return;

            try
            {
                Workout startWorkout = new Workout(await workoutService.StartFromWorkoutAsync(workout.Id));
                WeakReferenceMessenger.Default.Send(new WorkoutStartedMessage(startWorkout));
                await Shell.Current.GoToAsync("//active");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task SaveAsTemplateAsync(Workout workout)
        {
            try
            {
                var newTemplate = new Workout(await workoutService.TemplateFromWorkoutAsync(workout.Id));
                WeakReferenceMessenger.Default.Send(new WorkoutTemplateCreatedMessage(newTemplate));
                _ = Toast.Make($"{workout.Name} saved as template").Show();
                await Shell.Current.GoToAsync("//workouts");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Save failed", ex.Message, "OK");
            }
        }

        public async void Receive(DbImportedMessage message)
        {
            ResetPaging();
            await LoadFirst();
        }

        public void Receive(WorkoutFinishedMessage message)
        {
            Items.Insert(0, message.Value);
        }

        public void Receive(ExerciseUpdatedMessage message)
        {
            Exercise exercise = message.Value;
            foreach (var w in Items)
            {
                foreach (var we in w.WorkoutExercises)
                {
                    if (we.Exercise.Id == exercise.Id)
                    {
                        we.Exercise.Name = exercise.Name;
                    }
                }
            }
        }
    }
}