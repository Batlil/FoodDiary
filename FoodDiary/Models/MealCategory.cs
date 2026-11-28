using System.ComponentModel.DataAnnotations;

namespace FoodDiary.Models;

public class MealCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву категорії")]
    [StringLength(60, ErrorMessage = "Назва категорії не може перевищувати 60 символів")]
    public string Name { get; set; } = "";
}