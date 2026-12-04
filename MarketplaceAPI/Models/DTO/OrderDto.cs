namespace MarketplaceAPI.Models.DTO
{
    public class CheckoutDto
    {
        public string DeliveryType { get; set; } // "Pickup" или "Delivery"
        public int? PickupPointId { get; set; }
        public string Address { get; set; }
    }

    public class BuyNowDto : CheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string OrderDate { get; set; }
        public decimal TotalSum { get; set; }
        public string Status { get; set; }
        public string DeliveryType { get; set; }
        public string DeliveryInfo { get; set; }
    }
}