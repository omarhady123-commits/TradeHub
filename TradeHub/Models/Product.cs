using TradeHub.Models.Enums;

namespace TradeHub.Models
{
    public class Product
    {
       
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? UnitPrice { get; set; }
        public int StockQuantity { get; set; }
        public ProductCondition Condition { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public bool IsAvailable { get; set; } = true;
        public bool ShowInStore { get; set; } = true;
        public string SellerId { get; set; } = null!;
        public ApplicationUser Seller { get; set; } = null!;
        public List<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
        public List<Auction> Auctions { get; set; } = new List<Auction>();


    }
}
