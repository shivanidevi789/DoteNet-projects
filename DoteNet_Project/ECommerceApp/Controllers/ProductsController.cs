using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Models;
using System.Collections.Generic;

public class ProductsController : Controller
{
    private static List<Product> products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price = 50000 },
        new Product { Id = 2, Name = "Smartphone", Price = 30000 },
        new Product { Id = 3, Name = "Tablet", Price = 20000 }
    };

    public IActionResult Index()
    {
        return View(products);
    }
}
 