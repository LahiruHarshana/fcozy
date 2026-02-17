using Microsoft.AspNetCore.Mvc;
using CozyService.Models;

namespace CozyService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllProducts()
    {
        // නිදසුනක් ලෙස දත්ත කිහිපයක්
        var products = new List<Product>
        {
            new Product { Id = 1, ModelName = "Premium Wool", Material = "Wool", StockLevel = 150 },
            new Product { Id = 2, ModelName = "Summer Breeze", Material = "Cotton", StockLevel = 80 }
        };
        return Ok(products);
    }
}