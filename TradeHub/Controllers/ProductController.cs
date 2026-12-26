using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TradeHub.Models;
using TradeHub.Models.Enums;
using TradeHub.Services;
using TradeHub.Services.Exceptions;
using TradeHub.Services.Implementations;
using TradeHub.ViewModels;

namespace TradeHub.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }


        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!; // built-in claim


        [HttpGet,Authorize(Roles = "Business")]
        public async Task<IActionResult> AddProduct()
        {
            return View();
        }

        [HttpPost,Authorize(Roles = "Business")]
        public async Task<IActionResult> AddProduct(AddProductViewModel VM)
        {
            if (!ModelState.IsValid)
            {
                return View(VM);
            }
            try
            {
                await _productService.AddAsync(UserId, VM);
                TempData["Success"] = "Product added to your inventory.";
                return RedirectToAction("MyProducts");
            }
            catch(Exception ex) when (ex is BusinessRuleException or NotFoundException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(VM);
            }
        }

        [HttpGet,Authorize(Roles = "Business")]
        public async Task<IActionResult> MyProducts()
        {
            var Products = await _productService.GetAllProducts(UserId);
            return View(Products);
        }

        [HttpPost,Authorize(Roles = "Business")]
        public async Task<IActionResult> Edit(int Id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(Id);
                return View(product);

            }
            catch (Exception ex) when(ex is NotFoundException)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet, Authorize(Roles = "Business")]
        public async Task<IActionResult> Edit(EditProductViewModel VM)
        {

        }
    }
}
