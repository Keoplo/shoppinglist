namespace ShoppingList.Resources.AlbertHeijnApi.Models;

public record AhProductDto
{
    public int webshopId { get; set; }
    public string title { get; set; }
    public string salesUnitSize { get; set; }
    public string unitPriceDescription { get; set; }
    public List<AhImageDto> images { get; set; }
    public decimal currentPrice { get; set; }
    public string mainCategory { get; set; }
    public string subCategory { get; set; }
    public string brand { get; set; }
    public string descriptionHighlights { get; set; }
    public string descriptionFull { get; set; }
}