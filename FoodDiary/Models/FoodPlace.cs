using System.ComponentModel.DataAnnotations;

namespace FoodDiary.Models;

public class FoodPlace
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть місце приймання їжі")]
    [StringLength(60, ErrorMessage = "Назва місця не може перевищувати 60 символів")]
    public string Name { get; set; } = "";
}