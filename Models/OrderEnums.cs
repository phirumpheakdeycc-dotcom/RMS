using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Models;

public enum OrderType
{
    [Display(Name = "Dine-In")]
    DineIn = 0,
    Takeaway = 1,
    Delivery = 2
}

public enum OrderPriority
{
    Low = 0,
    Medium = 1,
    High = 2
}

public enum OrderStatus
{
    Pending = 0,
    Preparing = 1,
    Ready = 2,
    Served = 3,
    Canceled = 4,
    Paid = 5
}
