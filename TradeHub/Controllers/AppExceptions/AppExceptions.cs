namespace TradeHub.Controllers.AppExceptions
{
    public class AppExceptions : Exception
    {
        protected AppExceptions(string message) : base(message) { }
    }
}
