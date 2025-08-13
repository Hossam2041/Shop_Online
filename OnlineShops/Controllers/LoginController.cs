

namespace OnlineShops.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserManager<Users> userManager;
        private readonly SignInManager<Users> signInManager;

        public LoginController(UserManager<Users> userManager, SignInManager<Users> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        public IActionResult Account()
        {
            return View("Login", new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> SaveLogin(LoginViewModel log)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByNameAsync(log.UserName);
                if (user != null)
                {
                    var found = await userManager.CheckPasswordAsync(user, log.Password);
                    if (found)
                    {
                        await signInManager.SignInAsync(user, log.RemeberMe);
                        return RedirectToAction("CategoryMen", "GetData");
                    }
                }
                ModelState.AddModelError("", "اسم المستخدم أو كلمة المرور غير صحيحة");
            }
            return View("Login", log);
        }
    }

    }
