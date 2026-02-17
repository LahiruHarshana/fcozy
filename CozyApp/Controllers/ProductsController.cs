using Microsoft.AspNetCore.Mvc;

namespace CozyService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        var products = new[] { 
            new { Id = 1, Name = "Luxury Blanket", Price = 5000, Stock = 100 },
            new { Id = 2, Name = "Cozy Quilt", Price = 3500, Stock = 45 }
        };
        return Ok(products);
    }
}