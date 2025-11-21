using ShoppingList.Models.Products;

namespace ShoppingList.ResourceAccess.cs
{
    public interface IProductAccess
    {
        Task<ICollection<ProductModel>> GetProducts(string query);
    }
}
