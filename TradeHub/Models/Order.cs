using TradeHub.Models.Enums;

namespace TradeHub.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string SellerId { get; set; } = null!;
        public ApplicationUser Seller { get; set; } = null!;
        public string BuyerId { get; set; } = null!;
        public ApplicationUser Buyer { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public int? AuctionId { get; set; }
        public Auction? Auction { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
