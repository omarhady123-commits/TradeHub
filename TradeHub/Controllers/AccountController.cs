using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TradeHub.Models;
using TradeHub.Services.Interfaces;
using TradeHub.ViewModels;

namespace TradeHub.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly IAuthService _authService;
        public AccountController(SignInManager<ApplicationUser> signInManager, IAuthService authService)
        {
            _signInManager = signInManager;
            _authService = authService;
        }


        [HttpGet, AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }



        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel VM)
        {
            if(!ModelState.IsValid)
            {
                return View(VM);
            }
            var (result, user) = await _authService.RegisterAsync(VM);
            if(!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(VM);
            }
            await _signInManager.SignInAsync(user!, false);
            return RedirectToAction("Index", "Home");
        }



        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }



        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel VM)
        {
            if(!ModelState.IsValid)
            {
                return View(VM);
            }
            var (result, user) = await _authService.LoginAsync(VM);
            if(!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(VM);
            }
            List<Claim> claims = new List<Claim>()
            {
                new Claim("UserName",VM.UserName!),
            };
            await _signInManager.SignInWithClaimsAsync(user!, VM.RememberMe, claims);
            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
