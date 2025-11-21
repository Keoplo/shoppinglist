using ShoppingList.Managers.Models.Products;
using ShoppingList.Models.Products;

namespace Shopping.List.Managers.Common.Mappers;

public static class ProductMapper
{
    public static ProductDto ToProductDto(this ProductModel product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            Price = product.Price
        };
    }
}