using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineShops.Models;

namespace OnlineShops.Controllers
{
    public class RegsisterController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly SignInManager<Users> _signInManager;

        public RegsisterController(UserManager<Users> userManager, SignInManager<Users> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult ShowRegsister(RegsisterViewModel reg)
        {
            return View("Regsister", reg);
        }

        public async Task<IActionResult> SaveRegsister(RegsisterViewModel reg)
        {
            if (ModelState.IsValid)
            {
                var user = new Users()
                {
                    UserName = reg.FullName,
                    Email = reg.Email,
                    PhoneNumber = reg.Phone
                };

                IdentityResult result = await _userManager.CreateAsync(user, reg.Password);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, false);
                    return RedirectToAction("CategoryMen", "GetData");
                }

                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View("Regsister", reg);
        }

        [HttpPost]
        public async Task<IActionResult> Signout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Account", "Login");
        }

    }
}
