using ShoppingList.Models.Products;
using ShoppingList.Resources.Actions.Products;

namespace ShoppingList.ResourceAccess.cs.Implementations
{
    public class ProductAccess(IGetProducts getProducts) : IProductAccess
    {
        public async Task<ICollection<ProductModel>> GetProducts(string query)
        {
            var getProductsParameters = new GetProductsParameters
            {
                Query = query,
                
            };
            var products = await getProducts.Execute(getProductsParameters);
            return products;
        }
    }
}
