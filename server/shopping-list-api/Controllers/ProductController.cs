using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shopping.List.Managers;
using ShoppingList.Managers.Models.Products;

namespace shopping_list_api.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductController(IProductManager productManager) : ControllerBase
    {       
        [HttpGet]
        [AllowAnonymous]
        public async Task<List<ProductDto>> GetProducts(string query)
        {
            return await productManager.GetProducts(query);
        }
    }
}
