namespace TradeHub.Services.Interfaces
{
    public interface IImageStoreService
    {
        Task<string> SaveAsync(IFormFile file, string folde);
        Task Delete(string url);
    }
}
