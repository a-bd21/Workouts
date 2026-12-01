namespace Workouts.Api;

public record WorkoutDto(
    int Id,
    string Title,
    string Sport,
    string Exercise,
    DateOnly PerformedOn,
    int DurationMinutes,
    decimal? DistanceKm);