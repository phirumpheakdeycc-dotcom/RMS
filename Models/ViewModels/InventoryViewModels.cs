namespace RestaurantManagement.Models.ViewModels;

public class InventoryIndexViewModel
{
    public List<InventoryItem> Items { get; set; } = new();
    public List<StockTransaction> RecentTransactions { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public List<IngredientCategory> IngredientCategories { get; set; } = new();
    public List<IngredientUnit> IngredientUnits { get; set; } = new();
    public List<string> Units { get; set; } = new();
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public string? StockStatus { get; set; }
    public int TotalCount { get; set; }
    public int InStockCount { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
}

public class StockTransactionsViewModel
{
    public List<StockTransaction> Transactions { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public string? SearchTerm { get; set; }
    public string? TransactionType { get; set; }
    public string? Category { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Sort { get; set; } = "newest";
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public int TotalAllCount { get; set; }
    public Dictionary<string, int> TypeCounts { get; set; } = new();
}

public class MenuItemRecipeViewModel
{
    public MenuItem MenuItem { get; set; } = null!;
    public List<MenuItemIngredient> RecipeIngredients { get; set; } = new();
    public List<InventoryItem> AvailableInventoryItems { get; set; } = new();
    public List<StockTransaction> RelatedTransactions { get; set; } = new();
}
