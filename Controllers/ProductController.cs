using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        [Route("Product")]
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

        [HttpGet("status/{id:int}")]
        public IActionResult GetProductById(int id)
        {
            if (id < 0)
            {
                return BadRequest("Invalid product ID.");
            }
            else if (id == 0)
            {
                return RedirectToAction("GetProducts");
            }
            else if (id > 3)
            {
                return NotFound($"Product with ID {id} not found.");
            }
            var product = new Product { ID = id, Name = $"Product {id}" };
            return Json(product);
        }


        [HttpGet("File")]
        public IActionResult DownloadFile()
        {
            var file = System.IO.File.ReadAllBytes("wwwroot/img/laptop.jpg");
            return File(file, "application/jpg", "laptop.jpg");
        }
        //baseUrl/Product/Search?id=1&name=John&age=30
        //public IActionResult Search([FromQuery] int id, [FromQuery] string name, [FromQuery] int age)
        //{
        //    return Content($"Search Results: ID = {id}, Name = {name}, Age = {age}");
        //}

        public IActionResult Search(Filter filter)
        {
            return Content($"Search Results: ID = {filter.ID}, Name = {filter.Name}, Age = {filter.Age}");
        }

    }
}
