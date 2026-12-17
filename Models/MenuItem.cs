using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantManagement.Models;

public class MenuItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Menu item name is required.")]
    [StringLength(120, ErrorMessage = "Name cannot exceed 120 characters.")]
    [Display(Name = "Item Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 9999.99, ErrorMessage = "Price must be between $0.01 and $9,999.99.")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [StringLength(300)]
    [Display(Name = "Image")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Display Order")]
    public int DisplayOrder { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<MenuItemIngredient> Ingredients { get; set; } = new List<MenuItemIngredient>();
}
