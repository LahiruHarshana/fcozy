namespace CozyComfortApp.Models
{
    public class CheckoutViewModel
    {
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public string DistributorName { get; set; } = string.Empty;

       
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int TotalItems { get; set; } 

                public decimal TotalAmount => Quantity * UnitPrice;

        public string FullName { get; internal set; }
    }
}