namespace Workouts.Models;

public class Workout
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public DateOnly PerformedOn { get; set; }

    public int DurationMinutes { get; set; }

    public int WarmupMinutes { get; set; }

    public decimal? DistanceKm { get; set; }

    public WorkoutIntensity Intensity { get; set; }

    public string? Notes { get; set; }
}