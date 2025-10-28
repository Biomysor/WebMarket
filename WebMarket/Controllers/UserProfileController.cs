using BusinessLogic.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebMarket.Models;

namespace WebMarket.Controllers
{
    public class UserProfileController : Controller
    {
        private readonly IUserService _userService;

        public UserProfileController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Profile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return RedirectToAction("SignIn", "Auth");
            int userId = int.Parse(userIdClaim);

            var userInfo = await _userService.GetUserByIdAsync(userId);

            return View(userInfo);
        }

        public async Task<IActionResult> RedactProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return RedirectToAction("SignIn", "Auth");

            int userId = int.Parse(userIdClaim);
            var user = await _userService.GetUserByIdAsync(userId);

            var editModel = new UserEditModel
            {
                Id = user.Id,
                Fname = user.Fname,
                Lname = user.Lname,
                Email = user.Email,
                Address = user.Address,
                Phone = user.Phone
            };

            return View(editModel);
        }


        [HttpPost]
        public async Task<IActionResult> RedactProfile(UserEditModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userService.GetUserByIdAsync(model.Id);
            if (user == null)
                return NotFound();


            user.Fname = model.Fname;
            user.Lname = model.Lname;
            user.Email = model.Email;
            user.Address = model.Address;
            user.Phone = model.Phone;

            await _userService.RedactProfileAsycn(user);
            return RedirectToAction("Profile");
        }
    }
}
