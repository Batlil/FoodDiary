namespace FoodDiary.Models;

public class MealEntry
{
    public int Id { get; set; }

    public string DishName { get; set; } = "";

    public string? Notes { get; set; }

    public MealType MealType { get; set; }

    public int Calories { get; set; }

    public int? TargetCalories { get; set; }

    public DateOnly EatenOn { get; set; }

    public bool IsBalanced { get; set; }
}
