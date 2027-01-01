using System;
using TradeHub.Models;
using TradeHub.Models.Enums;
using TradeHub.Repositories.Interfaces;
using TradeHub.Services.Exceptions;
using TradeHub.Services.Interfaces;
using TradeHub.ViewModels;
using static System.Net.Mime.MediaTypeNames;

namespace TradeHub.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBusinessRepository _businessRepository;
        private readonly IImageStoreService _imageStoreService;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository, IBusinessRepository businessRepository, IImageStoreService imageStoreService)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _businessRepository = businessRepository;
            _imageStoreService = imageStoreService;
        }

        public async Task<int> AddAsync(string UserId, AddProductViewModel VM)
        {
            var business = await _businessRepository.GetByUserIdAsync(UserId)
                ?? throw new NotFoundException("Business not found for the given user.");

            if (business.VerificationStatus != VerificationStatus.Verified)
            {
                throw new BusinessRuleException("Business is not verified.");
            }

            if(VM.ShowInStore && VM.UnitPrice is null)
            {
                throw new BusinessRuleException("Unit price and ShowInStore must be provided together.");
            }

            if(VM.Images.Count > 10)
            {
                throw new BusinessRuleException("A product can have at most 10 images.");
            }

            if (VM.ShowInStore && (VM.UnitPrice is null || VM.UnitPrice <= 0))
            {
                throw new BusinessRuleException("A price greater than 0 is required to show the product in the store.");
            }

            var product = new Product
            {
                Name = VM.Name,
                Description = VM.Description,
                UnitPrice = VM.UnitPrice,
                StockQuantity = VM.StockQuantity,
                CategoryId = VM.CategoryId,
                Condition = VM.Condition,
                SellerId = UserId,
                ShowInStore = VM.ShowInStore,
                IsAvailable = VM.IsAvailable
            };

            var savedUrls = new List<string>();

            try
            {
                foreach(var file in VM.Images)
                {
                   savedUrls.Add(await _imageStoreService.SaveAsync(file,"Products"));
                }
                product.ProductImages = savedUrls
                    .Select((Url, i) => new ProductImage { ImageUrl = Url, DisplayOrder = i}).ToList();
                await _productRepository.AddAsync(product);
            }
            catch
            {
                foreach (var url in savedUrls)
                {
                    _imageStoreService.Delete(url);
                }
                throw new BusinessRuleException("The images have not been inserted");
            }

            return product.Id;
        }

        public async Task DeleteAsync(int Id)
        {
            var product = await _productRepository.GetByIdAsync(Id);
            if(product == null)
            {
                throw new NotFoundException("Product not Fiund");
            }
            await _productRepository.DeleteAsync(Id);
        }

        

        public async Task Edit(string UserId,EditProductViewModel VM)
        {
            var product = await _productRepository.GetByIdAsync(VM.Id);
            if(product == null)
            {
                throw new NotFoundException("Product not Fiund");
            }

            if(VM.ShowInStore && (VM.UnitPrice is null || VM.UnitPrice <= 0))
            {
                throw new BusinessRuleException("A price greater than 0 is required to show the product in the store.");
            }

            if(product.SellerId != UserId)
            {
                throw new BusinessRuleException("Not Found User");
            }

            var ToRemove = product.ProductImages.Where(i => VM.RemoveImageIds.Contains(i.Id))
                .ToList();

            var KeptCount = product.ProductImages.Count - ToRemove.Count;

            var NewCount = VM.NewImages?.Count ?? 0;

            if(NewCount +  KeptCount > 10)
            {
                throw new BusinessRuleException("A product can have at most 10 images.");
            }

            product.Condition = VM.Condition;
            product.Description = VM.Description;
            product.Name = VM.Name;
            product.UnitPrice = VM.UnitPrice;
            product.CategoryId = VM.CategoryId;
            product.StockQuantity = VM.StockQuantity;
            product.IsAvailable = VM.IsAvailable;
            product.ShowInStore = VM.ShowInStore;

            var NewUrls = new List<string>();
            try
            {
                foreach(var file in VM.NewImages ?? new())
                {
                    NewUrls.Add(await _imageStoreService.SaveAsync(file, "Product"));
                }

                foreach(var img in ToRemove)
                {
                    product.ProductImages.Remove(img);
                }

                foreach(var Url in NewUrls)
                {
                    product.ProductImages.Add(new ProductImage { ImageUrl = Url });
                }

                var ordered = product.ProductImages.OrderByDescending(i=>i.Id == VM.MainImageId)
                    .ThenBy(i=>i.DisplayOrder)
                    .ToList();

                for (int i = 0; i < ordered.Count; i++)
                    ordered[i].DisplayOrder = i;

                await _productRepository.UpdateAsync(product);


            }
            catch
            {
                foreach(var Url in NewUrls)
                {
                    await _imageStoreService.Delete(Url);
                }
                throw new BusinessRuleException("The images have not been inserted");
            }

            foreach(var img in ToRemove)
            {
                await _imageStoreService.Delete(img.ImageUrl!);
            }

        }

        public async Task<List<Product>> GetAllProducts(string UserId)
        {
            var products = await _productRepository.GetAllAsync(UserId);
            if(products == null || !products.Any())
            {
                throw new NotFoundException("No products found for the given user.");
            }
            return products;
        }

        public async Task<EditProductViewModel> GetForEditAsync(string userId, int Id)
        {
            var product = await _productRepository.GetByIdAsync(Id);

            if (product == null)
            {
                throw new NotFoundException("Product not Found");
            }

            if (product.SellerId != userId)
                throw new NotFoundException("Product not found.");

            var images = product.ProductImages.OrderBy(i => i.DisplayOrder).ToList();

            return new EditProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                UnitPrice = product.UnitPrice,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId,
                ShowInStore = product.ShowInStore,
                ExistingImages = product.ProductImages.OrderBy(i => i.DisplayOrder)
                                                    .Select(i => new ExistingImageViewModel { Id = i.Id,ImageUrl = i.ImageUrl!}).ToList(),
                MainImageId = product.ProductImages.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.Id
            };
        }

        public Task<Product> GetProductByIdAsync(int id)
        {
            var product = _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                throw new NotFoundException("Product not Found");
            }
            return product;
        }
    }
}
