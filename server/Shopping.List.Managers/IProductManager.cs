using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingList.Managers.Models.Products;

namespace Shopping.List.Managers
{
    public interface IProductManager
    {
        Task<List<ProductDto>> GetProducts(string query);
    }
}
