using System.ComponentModel.DataAnnotations;

namespace Workouts.Models;

public class Sport
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву виду спорту")]
    [StringLength(100, ErrorMessage = "Назва виду спорту не може перевищувати 100 символів")]
    public string Name { get; set; } = "";
}