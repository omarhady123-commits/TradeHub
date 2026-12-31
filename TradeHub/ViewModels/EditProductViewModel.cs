using System.ComponentModel.DataAnnotations;
using TradeHub.Models.Enums;

namespace TradeHub.ViewModels
{
    public class EditProductViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50, ErrorMessage = "Name cannot be longer than 50 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters long")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
        [MinLength(2, ErrorMessage = "Description must be at least 2 characters long")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Unit Price is required")]
        [Range(0.01, 100000000)]
        public decimal? UnitPrice { get; set; }
        [Required(ErrorMessage = "Quantity is required")]
        public int StockQuantity { get; set; }
        public bool ShowInStore { get; set; } = false;
        [Range(1, int.MaxValue, ErrorMessage = "Please select a category")]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Condition is required")]
        public ProductCondition Condition { get; set; }
        [Required]
        public List<IFormFile> Images { get; set; } = new();
        public List<ExistingImageViewModel> ExistingImages { get; set; } = new List<ExistingImageViewModel>();
        public List<int> RemoveImageIds { get; set; } = new List<int>();
        public int? MainImageId { get; set; }
        public List<IFormFile> NewImages { get; set; } = new List<IFormFile>();

        [Required]
        public bool IsAvailable { get; set; }
    }
}
