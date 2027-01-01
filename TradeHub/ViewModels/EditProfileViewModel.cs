using System.ComponentModel.DataAnnotations;

namespace TradeHub.ViewModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50, ErrorMessage = "Name cannot be longer than 50 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters long")]
        public string? FullName { get; set; }
        public string? CompanyName { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [MaxLength(100, ErrorMessage = "Address cannot be longer than 100 characters")]
        public string? Address { get; set; }
        [Phone(ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

    }
}
