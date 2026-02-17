namespace CozyComfortApp.Models
{
    public class FactoryRequest
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int RequestedQuantity { get; set; }
         public string DistributorEmail { get; set; }
        public string Status { get; set; } = "Pending";
    }
}