using FoodDiary.Models;

namespace FoodDiary.Api;

public record MealEntryDto(
    int Id,
    string DishName,
    MealType MealType,
    string Category,
    string Place,
    int Calories,
    int? TargetCalories,
    DateOnly EatenOn,
    bool IsBalanced
);