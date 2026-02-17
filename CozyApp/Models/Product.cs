namespace CozyComfortApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageName { get; set; } = string.Empty; 
        public int StockQuantity { get; set; }
        public string DistributorEmail { get; set; }
    }
}