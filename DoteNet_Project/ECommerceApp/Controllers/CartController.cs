using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Models;
using System.Collections.Generic;
using System.Linq;

public class CartController : Controller
{
    [HttpPost]
    public IActionResult AddToCart(int productId)
    {
        // Retrieve the cart from the session
        var cartItems = GetCartItems();

        // Simulate fetching the product
        var product = GetProductById(productId);
        if (product != null)
        {
            // Check if the product is already in the cart
            var cartItem = cartItems.FirstOrDefault(c => c.ProductId == product.Id);
            if (cartItem == null)
            {
                // Add a new item to the cart
                cartItems.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }
            else
            {
                // Increment the quantity
                cartItem.Quantity++;
            }

            // Save the updated cart to the session
            SaveCartItems(cartItems);
        }

        // Redirect back to the product list
        return RedirectToAction("Index", "Products");
    }

   
    public IActionResult Index()
    {
        var cartItems = GetCartItems();
        return View(cartItems);
    }

    private List<CartItem> GetCartItems()
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
        return cart;
    }

    private void SaveCartItems(List<CartItem> cartItems)
    {
        HttpContext.Session.SetObjectAsJson("Cart", cartItems);
    }

    private Product GetProductById(int productId)
    {
        // Simulated product database
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 50000 },
            new Product { Id = 2, Name = "Smartphone", Price = 30000 },
            new Product { Id = 3, Name = "Tablet", Price = 20000 }
        };
        
        
        return products.FirstOrDefault(p => p.Id == productId) 
           ?? throw new KeyNotFoundException($"Product {productId} not found");
}
}
