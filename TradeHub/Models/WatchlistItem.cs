namespace TradeHub.Models
{
    public class WatchlistItem
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
        public int AuctionId { get; set; }
        public Auction? Auction { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
