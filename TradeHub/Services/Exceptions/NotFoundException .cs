using TradeHub.Controllers.AppExceptions;

namespace TradeHub.Services
{
    public class NotFoundException : AppExceptions
    {
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
