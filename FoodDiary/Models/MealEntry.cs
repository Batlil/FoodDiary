using System.ComponentModel.DataAnnotations;

namespace FoodDiary.Models;

public class MealEntry
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву страви")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва страви має містити від 2 до 100 символів")]
    public string DishName { get; set; } = "";

    public string DishNameSearch { get; set; } = "";

    [StringLength(300, ErrorMessage = "Нотатки не можуть перевищувати 300 символів")]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "Оберіть прийом їжі")]
    public MealType MealType { get; set; }

    [Range(1, 5000, ErrorMessage = "Калорійність має бути в межах від 1 до 5000 ккал")]
    public int Calories { get; set; }

    [Range(100, 10000, ErrorMessage = "Цільова калорійність має бути від 100 до 10000 ккал")]
    public int? TargetCalories { get; set; }

    [Required(ErrorMessage = "Вкажіть дату")]
    public DateOnly EatenOn { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public bool IsBalanced { get; set; }

    public int MealCategoryId { get; set; }
    public MealCategory? MealCategory { get; set; }

    public int FoodPlaceId { get; set; }
    public FoodPlace? FoodPlace { get; set; }
}