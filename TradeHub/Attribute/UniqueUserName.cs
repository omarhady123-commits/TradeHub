using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using TradeHub.Data;

namespace TradeHub.Attribute
{
    public class UniqueUserName : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return null;
            }
            var username = value.ToString();
            var appDb = (AppDbContext)validationContext.GetService(typeof(AppDbContext));
            if (appDb == null)
            {
                throw new InvalidOperationException("AppDbContext is not available in ValidationContext. Ensure it is registered and passed correctly.");
            }
            var name = appDb.Businesses.FirstOrDefault(b => b.CompanyName == username);
            if (name != null)
            {
                return new ValidationResult("Username must be unique");
            }
            return ValidationResult.Success;
        }
    }
}
