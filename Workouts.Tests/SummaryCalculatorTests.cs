using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Workouts.Data;
using Workouts.Models;
using Workouts.Services;

namespace Workouts.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly WorkoutsContext db;

    public SummaryCalculatorTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<WorkoutsContext>()
            .UseSqlite(connection)
            .Options;

        db = new WorkoutsContext(options);
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    [Fact]
    public async Task BySportForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator.BySportAsync(db.Workouts);

        Assert.Empty(result);
    }

    [Fact]
    public async Task SingleWorkoutReturnsOneRowWithCountOne()
    {
        var sport = new Sport { Name = "Біг" };
        var exercise = new Exercise { Name = "Крос" };
        db.Sports.Add(sport);
        db.Exercises.Add(exercise);

        db.Workouts.Add(new Workout
        {
            Title = "Ранковий крос",
            TitleSearch = "ранковий крос",
            Sport = sport,
            Exercise = exercise,
            PerformedOn = new DateOnly(2026, 11, 10),
            DurationMinutes = 45
        });
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.BySportAsync(db.Workouts);

        var row = Assert.Single(result);
        Assert.Equal("Біг", row.Name);
        Assert.Equal(1, row.Count);
        Assert.Equal(45, row.Total);
    }

    [Fact]
    public async Task WorkoutsOfOneSportMergeIntoSingleRow()
    {
        var sport = new Sport { Name = "Плавання" };
        var exercise = new Exercise { Name = "Кроль" };
        db.Sports.Add(sport);
        db.Exercises.Add(exercise);

        db.Workouts.AddRange(
            new Workout
            {
                Title = "Басейн ранок",
                TitleSearch = "басейн ранок",
                Sport = sport,
                Exercise = exercise,
                PerformedOn = new DateOnly(2026, 11, 12),
                DurationMinutes = 40
            },
            new Workout
            {
                Title = "Басейн вечір",
                TitleSearch = "басейн вечір",
                Sport = sport,
                Exercise = exercise,
                PerformedOn = new DateOnly(2026, 11, 14),
                DurationMinutes = 50
            });
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.BySportAsync(db.Workouts);

        var row = Assert.Single(result);
        Assert.Equal("Плавання", row.Name);
        Assert.Equal(2, row.Count);
        Assert.Equal(90, row.Total);
    }

    [Fact]
    public async Task ByMonthGroupsDifferentMonthsIntoSeparateRows()
    {
        var sport = new Sport { Name = "Велоспорт" };
        var exercise = new Exercise { Name = "Велотренажер" };
        db.Sports.Add(sport);
        db.Exercises.Add(exercise);

        db.Workouts.AddRange(
            new Workout
            {
                Title = "Заїзд жовтень",
                TitleSearch = "заїзд жовтень",
                Sport = sport,
                Exercise = exercise,
                PerformedOn = new DateOnly(2026, 10, 20),
                DurationMinutes = 60
            },
            new Workout
            {
                Title = "Заїзд листопад",
                TitleSearch = "заїзд листопад",
                Sport = sport,
                Exercise = exercise,
                PerformedOn = new DateOnly(2026, 11, 5),
                DurationMinutes = 75
            });
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByMonthAsync(db.Workouts);

        Assert.Equal(2, result.Count);
        Assert.Equal("10.2026", result[0].Name);
        Assert.Equal(60, result[0].Total);
        Assert.Equal("11.2026", result[1].Name);
        Assert.Equal(75, result[1].Total);
    }

    [Fact]
    public async Task TotalReturnsOverallCountAndDuration()
    {
        var run = new Sport { Name = "Біг" };
        var gym = new Sport { Name = "Силові" };
        var exercise = new Exercise { Name = "Розминка" };
        db.Sports.AddRange(run, gym);
        db.Exercises.Add(exercise);

        db.Workouts.AddRange(
            new Workout
            {
                Title = "Пробіжка",
                TitleSearch = "пробіжка",
                Sport = run,
                Exercise = exercise,
                PerformedOn = new DateOnly(2026, 11, 1),
                DurationMinutes = 30
            },
            new Workout
            {
                Title = "Тренажерний зал",
                TitleSearch = "тренажерний зал",
                Sport = gym,
                Exercise = exercise,
                PerformedOn = new DateOnly(2026, 11, 2),
                DurationMinutes = 55
            });
        await db.SaveChangesAsync();

        var total = await SummaryCalculator.TotalAsync(db.Workouts);

        Assert.Equal("Усього", total.Name);
        Assert.Equal(2, total.Count);
        Assert.Equal(85, total.Total);
    }
}