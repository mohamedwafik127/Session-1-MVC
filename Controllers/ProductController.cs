using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return new ContentResult
            {
                Content = "<h1>ProductController Index</h1>",
                ContentType = "text/html"
            };
        }

        public IActionResult GetProducts()
        {
            var products = new List<Product>
            {
                new Product { ID = 1, Name = "LapTop" },
                new Product { ID = 2, Name = "Mouse" },
                new Product { ID = 3, Name = "Keyboard" }
            };

            return View(products);
        }
    }
}
