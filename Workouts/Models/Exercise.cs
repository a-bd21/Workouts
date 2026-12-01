using System.ComponentModel.DataAnnotations;

namespace Workouts.Models;

public class Exercise
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву вправи")]
    [StringLength(100, ErrorMessage = "Назва вправи не може перевищувати 100 символів")]
    public string Name { get; set; } = "";
}