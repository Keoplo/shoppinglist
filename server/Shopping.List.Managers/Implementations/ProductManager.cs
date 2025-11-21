using System.Linq;
using ShoppingList.Managers.Models.Products;
using Shopping.List.Managers.Common.Mappers;
using ShoppingList.ResourceAccess.cs;


namespace Shopping.List.Managers.Implementations
{
    public class ProductManager : IProductManager
    {
        
        private readonly IProductAccess _productAccess;

        public ProductManager(IProductAccess productAccess)
        {
            _productAccess = productAccess;
        }
        public async Task<List<ProductDto>> GetProducts(string query)
        {
            var products = await _productAccess.GetProducts(query);
            return products.Select(ProductMapper.ToProductDto).ToList();
        }
    }
}

