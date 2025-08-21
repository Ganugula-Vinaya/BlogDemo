using Microsoft.AspNetCore.Mvc;
using BlogDemo.Models;

namespace BlogDemo.Controllers
{
    public class ProductController : Controller
    {
        private static readonly List<Product> _products = new List<Product>
        {
                new Product {
                    Id = 1,
                    Name = "Wireless Mouse",
                    Price = 999.50m,
                    Description = "A sleek wireless mouse with ergonomic design and long battery life.",
                    Slug = "wireless-mouse",
                    CreatedAt = DateTime.Now
                    },
                new Product
                {
                    Id = 2,
                    Name = "Mechanical Keyboard",
                    Price = 3499.99m,
                    Description = "RGB backlit mechanical keyboard with blue switches and durable design.",
                    Slug = "mechanical-keyboard",
                    CreatedAt = DateTime.Now
                },
                new Product
                {
                    Id = 3,
                    Name = "Gaming Headset",
                    Price = 1999.00m,
                    Description = "Surround sound gaming headset with noise-cancelling microphone.",
                    Slug = "gaming-headset",
                    CreatedAt = DateTime.Now
                }
        };

        //Action methods will go here 
        [Route("product/{slug}")]
        public IActionResult Details(string slug)
        {
            var product = _products.FirstOrDefault(bp => bp.Slug == slug);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

    }
}