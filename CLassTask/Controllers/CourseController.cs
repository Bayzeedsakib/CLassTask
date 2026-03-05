using CLassTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLassTask.Controllers
{
    public class CourseController:Controller
    {
        [Route("Course/List")]
        [Route("Course/List/{Semester?}")]
        public IActionResult List(int? semester)
        {
            List<Course> courses = new List<Course>
            {
                new Course {Id = 1, Title = ".NET", Credit = 3, Semester = 11},
                new Course {Id = 2, Title = "Phycis", Credit = 3, Semester = 2},
                new Course {Id = 3, Title = "Device Lab", Credit = 1, Semester = 6},
                new Course {Id = 4, Title = "Advnc WebTech", Credit = 3, Semester = 11},
                new Course {Id = 5, Title = "Mobile Application", Credit = 3, Semester = 11},
                new Course {Id = 6, Title = "Phycis Lab", Credit = 1, Semester = 3},
                new Course {Id = 7, Title = "Math 4", Credit = 3, Semester = 4}
            };

            if(semester != null)
            {
                courses = courses.Where(c => c.Semester == semester).ToList();
            }

            return View(courses);
        }

        
        
    }
}
