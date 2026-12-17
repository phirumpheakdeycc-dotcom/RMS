using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models;

public class IngredientCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(80, ErrorMessage = "Category name cannot exceed 80 characters.")]
    public string Name { get; set; } = string.Empty;
}
