namespace ShoppingList.Models.Products
{
    public class ProductModel
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public string ImageUrl { get; init; }
        public decimal Price { get; init; }
        public string Brand { get; init; }
    }
}
