using CLassTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLassTask.Controllers
{
    public class BookController : Controller
    {
        [Route("Book/List")]
        [Route("Book/List/{category}")]
        public IActionResult List(string? category)
        {
            List<Book> books = new List<Book>
            {
                new Book {Id = 1, Title = "Project Hail Mary", Author = "Andy Weir", Category = "Programming"},
                new Book {Id = 2, Title = "Atomic Habits", Author = "James Clear", Category = "Psychology"},
                new Book {Id = 3, Title = "Circe", Author = "Madeline Miller", Category = "Fantasy"},
                new Book {Id = 4, Title = "The Silent Patient", Author = "Alex", Category = "Psychology"},
                new Book {Id = 5, Title = "Bhaubhau", Author = "Hitler", Category = "Fantasy"},
                new Book {Id = 6, Title = "Sixers", Author = "Gayle", Category = "Fantasy"},
            };

            if (!string.IsNullOrEmpty(category))
            {
                books = books.Where(b => b.Category == category).ToList();
            }

            return View(books);
        }
    }
}