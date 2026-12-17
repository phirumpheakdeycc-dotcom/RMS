using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models;

public class TableZone
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Zone name is required.")]
    [StringLength(40, ErrorMessage = "Zone name cannot exceed 40 characters.")]
    public string Name { get; set; } = string.Empty;
}
