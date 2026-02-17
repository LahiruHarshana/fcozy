namespace CozyComfortApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? SellerEmail { get; set; } = string.Empty;
        public string? ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public string? DistributorEmail { get; set; }
        public string? CustomerName { get; set; }
        public string Status { get; set; } = "Pending"; 
    }
}