using Microsoft.AspNetCore.Mvc;
using listlab.Models;
namespace listlab.Controllers
{
    public class ListsController : Controller
    {
       private static List<Product> products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 25000m, Category = "Electronics", Description = "High performance laptop for work and gaming." },
            new Product { Id = 2, Name = "Headphones", Price = 1500m, Category = "Electronics", Description = "Noise cancelling wireless headphones." },
            new Product { Id = 3, Name = "Keyboard", Price = 900m, Category = "Accessories", Description = "Mechanical RGB keyboard." },
            new Product { Id = 4, Name = "Mouse", Price = 450m, Category = "Accessories", Description = "Ergonomic wireless mouse." },
            new Product { Id = 5, Name = "Desk Lamp", Price = 350m, Category = "Home", Description = "LED lamp with adjustable brightness." }
        };
            // GET: ListsController
    public IActionResult Index(string? search, string? category)
    {
        var result = new List<Product>();

        foreach (var p in products)
        {
            bool matchSearch = string.IsNullOrEmpty(search) || p.Name.ToLower().Contains(search.ToLower());
            bool matchCategory = string.IsNullOrEmpty(category) || p.Category.ToLower() == category.ToLower();

            if (matchSearch && matchCategory)
            {
                result.Add(p);
            }
        }
        return View(result);
    }
        
         public ActionResult Details(int id)
       
        {
            var product=products.Find(p=>p.Id==id );
            if (product ==null)return NotFound();
            return View(product);
        }

    }
}
