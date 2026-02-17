namespace CozyService.Models;

public class StockRequest
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public string DistributorName { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Pending"; // Pending, In Production, Shipped
}