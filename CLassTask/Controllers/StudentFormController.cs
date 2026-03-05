using CLassTask.Models;
using CLassTask.Models.Home;
using Microsoft.AspNetCore.Mvc;

namespace CLassTask.Controllers
{
    public class StudentFormController:Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(StudentForm obj)
        {
            if (ModelState.IsValid)
            {
                TempData["Message"] = "Login Successful";
                return RedirectToAction("Login");
            }
            return View(obj);
        }
    }
}
