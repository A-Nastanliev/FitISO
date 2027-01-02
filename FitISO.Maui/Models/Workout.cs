using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FitISO.Maui.Models
{
    public partial class Workout : ObservableObject
    {
        [ObservableProperty]
        int id;
        [ObservableProperty]
        string name;
        [ObservableProperty]
        int? sortOrder;
        [ObservableProperty]
        DateTime? startTime;
        [ObservableProperty]
        DateTime? endTime;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalSets))]
        ObservableCollection<WorkoutExercise> workoutExercises = new();
        [ObservableProperty]
        bool isFavorite;
        [ObservableProperty]
        bool isExpanded;
        public int TotalSets => WorkoutExercises.Sum(e => e.SetCount);

        public Workout() { }

        public Workout(FitISO.Data.Models.Workout workout)
        {
            Id = workout.Id;
            Name = workout.Name;
            SortOrder = workout.SortOrder;
            StartTime = workout.StartTime;
            EndTime = workout.EndTime;
            foreach (var we in workout.WorkoutExercises)
            {
                WorkoutExercises.Add(new WorkoutExercise(we));
            }
        }
    }
}
