using Microsoft.AspNetCore.Mvc;
using CozyService.Models;

namespace CozyService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockRequestController : ControllerBase
{
    [HttpPost]
    public IActionResult CreateRequest([FromBody] StockRequest request)
    {
        if (request == null) return BadRequest();
        
        // ඇණවුම ලැබුණු බව තහවුරු කිරීම
        request.Status = "Received";
        return Ok(new { Message = "Stock request received by Manufacturer.", RequestId = request.Id });
    }
}