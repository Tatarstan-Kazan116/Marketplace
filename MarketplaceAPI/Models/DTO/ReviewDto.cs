namespace MarketplaceAPI.Models.DTO
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int Score { get; set; }
        public string Comment { get; set; }
        public string Date { get; set; }
    }
    public class CreateReviewDto { public int ProductId { get; set; } public int Score { get; set; } public string Comment { get; set; } }
}