using TradeHub.Services.Exceptions;
using TradeHub.Services.Interfaces;

namespace TradeHub.Services.Implementations
{
    public class ImageStoreService : IImageStoreService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxBytes = 5 * 1024 * 1024;  

        readonly IWebHostEnvironment _env;
        public ImageStoreService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task Delete(string url)
        {
            /*
            var webRoot = @"C:\TradeHub\wwwroot";               
            var url     = "/uploads/products/3f2b8c1e.jpg";  


            Step 1: TrimStart
            uploads/products/3f2b8c1e.jpg

            Step 2: Replace
            uploads\products\3f2b8c1e.jpg

            Step 3: Combine
            C:\TradeHub\wwwroot\uploads\products\3f2b8c1e.jpg
             */
            var path = Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            else
            {
                throw new BusinessRuleException("File not found.");
            }
        }

        public async Task<string> SaveAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
            {
                throw new BusinessRuleException("File is empty.");
            }

            if(file.Length > MaxBytes)
            {
                throw new BusinessRuleException("File size exceeds the maximum allowed size of 5 MB.");
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if(!AllowedExtensions.Contains(ext))
            {
                throw new BusinessRuleException($"File extension '{ext}' is not allowed. Allowed extensions are: {string.Join(", ", AllowedExtensions)}");
            }

            var fileName = $"{Guid.NewGuid()}{ext}";
            var dir = Path.Combine(_env.WebRootPath,"Uploads", folder);
            // Creates the folder if it doesn't exist. If it already exists, it does nothing (no error).
            Directory.CreateDirectory(dir);


            // Opens a new empty file at:
            // C:\TradeHub\wwwroot\uploads\products\3f2b8c1e-9d4a-4e7b-a1c5-6b0f2d8e7a91.jpg
            // FileMode.Create = create it, or overwrite it if it exists
            await using var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/Uploads/{folder}/{fileName}";
        }
    }
}
