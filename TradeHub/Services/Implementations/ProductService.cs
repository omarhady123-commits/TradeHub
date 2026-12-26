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

            if(VM.Images.Count > 5)
            {
                throw new BusinessRuleException("You can upload a maximum of 5 images.");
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
                throw;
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

        public async Task Edit(int Id,EditProductViewModel VM)
        {
            var product = await _productRepository.GetByIdAsync(Id);
            if(product == null)
            {
                throw new NotFoundException("Product not Fiund");
            }

            if(VM.ShowInStore && (VM.UnitPrice is null || VM.UnitPrice <= 0))
            {
                throw new BusinessRuleException("A price greater than 0 is required to show the product in the store.");
            }



            var EditedUrls = new List<string>();
            try
            {
                foreach(var file in VM.Images)
                {
                    EditedUrls.Add(await _imageStoreService.)
                }
            }

            product.Condition = VM.Condition;
            product.Description = VM.Description;
            product.Name = VM.Name;
            product.UnitPrice = VM.UnitPrice;
            product.CategoryId = VM.CategoryId;
            product.StockQuantity = VM.StockQuantity;
            product.IsAvailable = VM.IsAvailable;
            product.ShowInStore = VM.ShowInStore;
            await _productRepository.UpdateAsync(product);
        }

        public Task<List<Product>> GetAllProducts(string UserId)
        {
            return _productRepository.GetAllAsync(UserId);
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
