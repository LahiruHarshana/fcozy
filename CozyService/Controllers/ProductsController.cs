using Microsoft.AspNetCore.Mvc;
using CozyService.Models;
using Microsoft.EntityFrameworkCore;

namespace CozyService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly CozyDbContext _context;

    public ProductsController(CozyDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _context.Set<Product>()
            .AsNoTracking()
            .ToListAsync();

        return Ok(products);
    }
}