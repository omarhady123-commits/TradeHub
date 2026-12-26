using TradeHub.Models.Enums;

namespace TradeHub.Models
{
    public class Auction
    {
        public int Id { get; set; }
        public decimal CurrentPrice { get; set; }
        public int Quantity { get; set; }
        public bool CompaniesOnly { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal StartingPrice { get; set; }
        public decimal MinimumBidIncrement { get; set; }
        public decimal? ReservePrice { get; set; }
        public AuctionStatus AuctionStatus { get; set; }
        public List<Bid> Bids { get; set; } = new List<Bid>();
        public Order? Order { get; set; } = null;

    }
}
