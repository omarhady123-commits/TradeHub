using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TradeHub.Enum;

namespace TradeHub.Models
{
    public class ApplicationUser : IdentityUser
    {
        
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        [NotMapped]
        public bool CanBid => IsActive;
        public Business? Business { get; set; } = null;
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Bid> Bids { get; set; } = new List<Bid>();
        public List<Order> BuyerOrders { get; set; } = new List<Order>();
        public List<Order> SellerOrders { get; set; } = new List<Order>();
        public List<Notification> Notifications { get; set; } = new List<Notification>();


    }
}
