using CLassTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLassTask.Controllers
{
    public class StudentController:Controller
    {
        public IActionResult Profile(int id)
        {
            Student student = new Student
            {
                Name = "Student" + id,
                Id = id,
                Age = 25,
                Department = "Cse",
                CGPA = 3.5f
            };
            return View(student);
        }
    }
}
