using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RestaurantManagement.Models.ViewModels;

public class MenuItemFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Menu item name is required.")]
    [StringLength(120, ErrorMessage = "Name cannot exceed 120 characters.")]
    [Display(Name = "Item Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 9999.99, ErrorMessage = "Price must be between $0.01 and $9,999.99.")]
    public decimal Price { get; set; }

    [Display(Name = "Current Image")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Upload Image")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Available for Ordering")]
    public bool IsAvailable { get; set; } = true;

    [Required(ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public IEnumerable<SelectListItem>? Categories { get; set; }
}

public class MenuItemListViewModel
{
    public List<MenuItem> Items { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public string Sort { get; set; } = "order";
    public List<Category> Categories { get; set; } = new();
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
