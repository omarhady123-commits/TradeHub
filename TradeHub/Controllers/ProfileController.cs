using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TradeHub.Services;
using TradeHub.Services.Exceptions;
using TradeHub.Services.Interfaces;
using TradeHub.ViewModels;

namespace TradeHub.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!; // built-in claim


        [HttpGet, Authorize(Roles = "User")]
        public async Task<IActionResult> Myprofile()
        {
            try
            {
                var user = await _profileService.GetProfileAsync(UserId);
                return View(user);
            }
            catch (Exception ex) when (ex is NotFoundException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View();

            }
        }
        [HttpGet, Authorize(Roles = "User")]
        public async Task<IActionResult> Edit(string userId)
        {
            try
            {
                var user = await _profileService.GetProfileAsync(userId);
                return View(user);
            }
            catch (Exception ex) when (ex is NotFoundException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View();
            }
        }

        [HttpPost, Authorize(Roles = "User")]
        public async Task<IActionResult> SaveEdit(EditProfileViewModel VM)
        {
            if(!ModelState.IsValid)
            {
                return View(VM);
            }
            try
            {
                await _profileService.UpdateProfileAsync(UserId, VM);
                TempData["Success"] = "Profile updated.";
                return RedirectToAction(nameof(Myprofile));
            }
            catch (Exception ex) when (ex is BusinessRuleException or NotFoundException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(VM);
            }
        }

    }
}
