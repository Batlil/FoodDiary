using System.ComponentModel.DataAnnotations;

namespace FoodDiary.Models;

public class MealEntry
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву страви")]
    [StringLength(120, ErrorMessage = "Назва страви не може перевищувати 120 символів")]
    public string DishName { get; set; } = "";

    [StringLength(400, ErrorMessage = "Нотатка не може перевищувати 400 символів")]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "Оберіть прийом їжі")]
    public MealType MealType { get; set; }

    [Range(1, 10000, ErrorMessage = "Калорійність має бути в межах від 1 до 10000 ккал")]
    public int Calories { get; set; }

    [Range(1, 10000, ErrorMessage = "Цільова калорійність має бути в межах від 1 до 10000 ккал")]
    public int? TargetCalories { get; set; }

    public DateOnly EatenOn { get; set; }

    public bool IsBalanced { get; set; }
}
