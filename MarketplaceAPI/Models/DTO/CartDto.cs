namespace MarketplaceAPI.Models.DTO
{
    public class CartItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Sum { get; set; }
    }

    public class UpdateCartItemDto { public int Quantity { get; set; } }
    public class AddToCartDto { public int ProductId { get; set; } public int Quantity { get; set; } = 1; }
}