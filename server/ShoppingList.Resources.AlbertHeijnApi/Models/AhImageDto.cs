namespace ShoppingList.Resources.AlbertHeijnApi.Models;

public record AhImageDto
{
    public int width { get; set; }
    public int height { get; set; }
    public string url { get; set; }
}