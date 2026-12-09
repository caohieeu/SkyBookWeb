using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SkyBookWeb.Application.Interfaces;
using SkyBookWeb.Core.Entities;
using SkyBookWeb.Helpers;
using SkyBookWeb.Models.ViewModels;

namespace SkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IApplicationUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        public UserController(IApplicationUserService userService,
            UserManager<ApplicationUser> userManager)
        {
            _userService = userService;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> ChangePassword(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if(user == null)
            {
                return NotFound();
            }

            var adminChangePassword = new AdminChangePasswordVM
            {
                UserId = user.Id,
                UserEmail = user.Email,
                UserName = user.UserName,
            };
            return View(adminChangePassword);
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(AdminChangePasswordVM changePasswordVM)
        {
            if(!ModelState.IsValid)
            {
                return View(changePasswordVM);
            }

            var user = await _userManager.FindByIdAsync(changePasswordVM.UserId);
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, changePasswordVM.NewPassword);
            if(!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(changePasswordVM);
            }

            TempData["Success"] = "Update password successfully";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> RoleManagement(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            var roleManagerVM = new RoleManagementVM
            {
                ApplicationUser = user,
                RoleList = PopulateDataHelpers.PopulateRoleData()
            };
            return View(roleManagerVM);
        }
    }
}
