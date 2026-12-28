using FitISO.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FitISO.Maui.Services.Backup
{
    public class DatabaseImportService
    {
        public Task ImportAsync(Stream source) => Task.Run(async () =>
        {
            var dbPath = App.DatabasePath;
            var stagingPath = dbPath + ".import";

            try
            {
                DeleteDatabaseFiles(stagingPath);

                await using (var destination = File.Create(stagingPath))
                    await source.CopyToAsync(destination);

                MigrateStaged(stagingPath);

                SqliteConnection.ClearAllPools();
                DeleteSidecars(dbPath);
                File.Move(stagingPath, dbPath, overwrite: true);
            }
            finally
            {
                DeleteDatabaseFiles(stagingPath);
            }
        });

        static void MigrateStaged(string path)
        {
            var options = new DbContextOptionsBuilder<FitDbContext>()
                .UseSqlite($"Data Source={path};Pooling=False")
                .Options;

            using var db = new FitDbContext(options);

            var known = db.Database.GetMigrations().ToHashSet();
            var applied = db.Database.GetAppliedMigrations().ToList();

            if (!applied.Any(known.Contains))
                throw new InvalidOperationException("This file isn't a FitISO backup.");

            if (applied.Any(migration => !known.Contains(migration)))
                throw new InvalidOperationException(
                    "This backup was made with a newer version of FitISO. Update the app, then import it again.");

            db.Database.Migrate();
        }

        static void DeleteDatabaseFiles(string path)
        {
            File.Delete(path);
            DeleteSidecars(path);
        }

        static void DeleteSidecars(string path)
        {
            File.Delete(path + "-wal");
            File.Delete(path + "-shm");
        }
    }
}