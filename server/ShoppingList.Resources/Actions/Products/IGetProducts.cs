using ShoppingList.Models.Products;

namespace ShoppingList.Resources.Actions.Products
{
    public record GetProductsParameters
    {
        public required string Query { get; init; }
        public string SortOn { get; init; }
        public Dictionary<string, string> Headers {get; init; } = new Dictionary<string, string>{{"X-Application", "AHWEBSHOP"}};
       
    }
    public interface IGetProducts : IResourceAction<GetProductsParameters, ICollection<ProductModel>?>;
    
}
