using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models;

public class IngredientUnit
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Unit name is required.")]
    [StringLength(30, ErrorMessage = "Unit name cannot exceed 30 characters.")]
    public string Name { get; set; } = string.Empty;
}
