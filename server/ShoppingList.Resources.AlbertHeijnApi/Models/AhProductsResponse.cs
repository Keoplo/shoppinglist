namespace ShoppingList.Resources.AlbertHeijnApi.Models;

public record AhProductsResponse
{
    public List<AhProductDto> products { get; init; }
}