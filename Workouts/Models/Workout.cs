using System.ComponentModel.DataAnnotations;

namespace Workouts.Models;

public class Workout
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву тренування")]
    [StringLength(150, ErrorMessage = "Назва тренування не може перевищувати 150 символів")]
    public string Title { get; set; } = "";

    public DateOnly PerformedOn { get; set; }

    [Range(1, 1440, ErrorMessage = "Тривалість тренування має бути від 1 до 1440 хвилин")]
    public int DurationMinutes { get; set; }

    [Range(0, 300, ErrorMessage = "Тривалість розминки має бути від 0 до 300 хвилин")]
    public int WarmupMinutes { get; set; }

    [Range(0.01, 1000, ErrorMessage = "Дистанція має бути від 0,01 до 1000 км")]
    public decimal? DistanceKm { get; set; }

    public WorkoutIntensity Intensity { get; set; }

    [StringLength(500, ErrorMessage = "Нотатки не можуть перевищувати 500 символів")]
    public string? Notes { get; set; }
    public int SportId { get; set; }
    public Sport? Sport { get; set; }

    public int ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }

    public string TitleSearch { get; set; } = "";
}