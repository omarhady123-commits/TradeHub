using TradeHub.Controllers.AppExceptions;

namespace TradeHub.Services.Exceptions
{
    public class BusinessRuleException : AppExceptions
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}