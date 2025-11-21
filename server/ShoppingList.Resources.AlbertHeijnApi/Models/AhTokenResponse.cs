namespace ShoppingList.Resources.AlbertHeijnApi.Models;

public record AhTokenResponse
{
    public string access_token { get; init; }
    public string refresh_token { get; init; }
    public int expires_in { get; init; }
}