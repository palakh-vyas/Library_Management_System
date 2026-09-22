using Library_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    public class AccountController : Controller
    {
        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Username == "admin" &&
                    model.Password == "admin123")
                {
                    HttpContext.Session.SetString("Username", model.Username);

                    return RedirectToAction("Landing", "Home");
                }

                ViewBag.Error = "Invalid username or password.";
            }

            return View(model);
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
