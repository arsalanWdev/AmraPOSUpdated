using System;

namespace AmraPOS
{
    public class Sale
    {
        public int SaleId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime SaleDate { get; set; }
        public double DiscountPercent { get; set; }
        public double TaxPercent { get; set; }
        public double SubTotal { get; set; }
        public double DiscountAmount { get; set; }
        public double TaxAmount { get; set; }
        public double TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public double AmountReceived { get; set; }
        public double ChangeReturned { get; set; }

        public Sale(int saleId, int customerId, string customerName, DateTime saleDate)
        {
            SaleId = saleId;
            CustomerId = customerId;
            CustomerName = customerName;
            SaleDate = saleDate;
            PaymentMethod = "Cash";
            AmountReceived = 0;
            ChangeReturned = 0;
        }
    }
}
