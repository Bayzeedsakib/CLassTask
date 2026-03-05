using CLassTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLassTask.Controllers
{
    public class ProductController:Controller
    {   
            List<Product> products = new List<Product>
            {
                new Product {Id = 1, Name = "Laptop", Price = 55, Category = "Electronics" },
                new Product {Id = 2, Name = "Dj", Price = 155, Category = "Accessories" },
                new Product {Id = 3, Name = "Car", Price = 255, Category = "Toy" },
                new Product {Id = 4, Name = "Serum", Price = 355, Category = "Skincare" },
            };
        
        public IActionResult List()
        {
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

    }
}
