using CLassTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLassTask.Controllers
{
    public class EmployeeController:Controller
    {
        List<Employee> employees = new List<Employee>
        {
            new Employee {Name = "Wasim", Salary = 70000, Designation = "Shop Owner"},
            new Employee {Name = "Akash", Salary = 25000, Designation = "Junoir Engineer"},
            new Employee {Name = "batash", Salary = 2000, Designation = "Manager"}
        };

        [Route("employee/employeedata")]
        public IActionResult EmployeeData()
        {
            return View(employees);
        }

    }
}
