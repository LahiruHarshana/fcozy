namespace CozyComfortApp.Models
{
    public class QuotationViewModel
    {
        public string DistributorName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Status { get; set; } = "Received";
        public bool IsBestPrice { get; set; }
    }

    public class QuotationSummaryViewModel
    {
        public List<QuotationViewModel> Quotations { get; set; } = new();
        public decimal Subtotal { get; set; }
        public int TotalItems { get; set; }
    }
}