namespace MarketplaceAPI.Models.DTO
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ImagePath { get; set; }
        public int StockQuantity { get; set; }
        public int PackQuantity { get; set; }
        public bool IsAvailable { get; set; }
        public double Rating { get; set; }
    }

    public class ProductCreateDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string ImagePath { get; set; }
        public int StockQuantity { get; set; }
        public int PackQuantity { get; set; }
        public bool IsAvailable { get; set; }
    }
}