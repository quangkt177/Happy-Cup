namespace Happy_Cup.Models;

public class CatalogFilterViewModel
{
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? Search { get; set; }
    public string? Sort { get; set; }
    public string? PriceRange { get; set; }
}
