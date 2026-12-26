using System.ComponentModel.DataAnnotations;
using TradeHub.Attribute;
using TradeHub.Enum;

namespace TradeHub.ViewModels
{
    public class RegisterViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "User Name is required")]
        [MaxLength(50, ErrorMessage = "User Name cannot be longer than 50 characters")]
        [MinLength(3, ErrorMessage = "User Name must be at least 3 characters long")]
        [UniqueUserName]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match")]
        public string? ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        [Required(ErrorMessage = "phone Number is required")]
        [MinLength(11, ErrorMessage = "phone Number must be at least 11 Numbers long")]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        public AccountType AccountType { get; set; }
        [Required(ErrorMessage = "Address is required")]
        [MaxLength(50, ErrorMessage = "Address cannot be longer than 50 characters")]
        [MinLength(3, ErrorMessage = "Address must be at least 3 characters long")]
        public string? Address { get; set; }

    }
}
