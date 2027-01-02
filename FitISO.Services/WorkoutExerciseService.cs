using FitISO.Data;
using FitISO.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FitISO.Services
{
    public class WorkoutExerciseService
    {
        readonly IDbContextFactory<FitDbContext> _contextFactory;

        public WorkoutExerciseService(IDbContextFactory<FitDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<WorkoutExercise> CreateAsync(int workoutId, int exerciseId)
        {
            using var _context = _contextFactory.CreateDbContext();

            var max = await _context.WorkoutExercises
                .Where(we => we.WorkoutId == workoutId)
                .MaxAsync(we => we.SortOrder);

            var workoutExercise = new WorkoutExercise
            {
                WorkoutId = workoutId,
                ExerciseId = exerciseId,
                SortOrder = (max ?? -1) + 1
            };

            _context.WorkoutExercises.Add(workoutExercise);
            await _context.SaveChangesAsync();
            return workoutExercise;
        }

        public async Task<WorkoutExercise> UpdateAsync(int id, int? exerciseId = null)
        {
            using var _context = _contextFactory.CreateDbContext();
            var workoutExercise = await _context.WorkoutExercises.FindAsync(id);
            if (workoutExercise == null)
                throw new KeyNotFoundException($"WorkoutExercise {id} was not found.");

            if (exerciseId.HasValue)
                workoutExercise.ExerciseId = exerciseId.Value;

            await _context.SaveChangesAsync();
            return workoutExercise;
        }

        public async Task ReorderAsync(int workoutId, List<int> orderedIds)
        {
            using var _context = _contextFactory.CreateDbContext();
            var workoutExercises = await _context.WorkoutExercises
                .Where(we => we.WorkoutId == workoutId)
                .ToListAsync();

            foreach (var workoutExercise in workoutExercises)
                workoutExercise.SortOrder = orderedIds.IndexOf(workoutExercise.Id);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var _context = _contextFactory.CreateDbContext();
            var workoutExercise = await _context.WorkoutExercises.FindAsync(id);
            if (workoutExercise == null)
                throw new KeyNotFoundException($"WorkoutExercise {id} was not found.");

            _context.WorkoutExercises.Remove(workoutExercise);
            await _context.SaveChangesAsync();
        }
    }
}