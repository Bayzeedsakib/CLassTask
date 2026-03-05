using CLassTask.Models.Home;
using Microsoft.AspNetCore.Mvc;

namespace CLassTask.Controllers
{
    public class LoginModelController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Login");
            }
            return View(obj);
        }

        public IActionResult Registration()
        {
            return View(new RegistrationModel());
        }

        [HttpPost]
        public IActionResult Registration(RegistrationModel obj)
        {
            if (ModelState.IsValid)
            {
                TempData["Message"] = "Registration Successful";
                return RedirectToAction("Login"); 
            }
            return View(obj);
        }
    }
}
