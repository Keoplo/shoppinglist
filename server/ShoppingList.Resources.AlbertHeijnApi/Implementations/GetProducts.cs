using System.Net.Http.Headers;
using ShoppingList.Models.Products;
using ShoppingList.Resources.Actions.Products;
using ShoppingList.Resources.AlbertHeijnApi.Models;

namespace ShoppingList.Resources.AlbertHeijnApi.Implementations
{
    public class GetProducts : IGetProducts
    {
        public async Task<ICollection<ProductModel>?> Execute(GetProductsParameters parameters)
        {
            var token = await FetchToken();
            var url = $"https://api.ah.nl/mobile-services/product/search/v2?query={Uri.EscapeDataString(parameters.Query)}";
            if (!string.IsNullOrEmpty(parameters.SortOn))
                url += $"&sortOn={Uri.EscapeDataString(parameters.SortOn)}";

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            client.DefaultRequestHeaders.Add("X-Application", "AHWEBSHOP");
           
            var response = await client.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            var apiResult = System.Text.Json.JsonSerializer.Deserialize<AhProductsResponse>(json);
            var products = apiResult?.products?.Select(dto => new ProductModel
            {
                Id = dto.webshopId,
                Name = dto.title,
                Price = dto.currentPrice,
                Description = dto.descriptionFull,
                Brand = dto.brand,
                ImageUrl = dto.images.FirstOrDefault().url
                // Map other fields as needed
            }).ToList();

            return products;
        }
        
        private async Task<string> FetchToken()
        {
            var url = "https://api.ah.nl/mobile-auth/v1/auth/token/anonymous";
            using var client = new HttpClient();
            var body = new { clientId = "appie" };
            var json = System.Text.Json.JsonSerializer.Serialize(body);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            var jsonResponse = await response.Content.ReadAsStringAsync();
           
            var tokenResponse = System.Text.Json.JsonSerializer.Deserialize<AhTokenResponse>(jsonResponse);
            // Implement token fetching logic here
            return tokenResponse.access_token;
        }
    }
}


