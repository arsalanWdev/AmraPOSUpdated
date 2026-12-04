using System;

namespace AmraPOS
{
    public class SaleReturn
    {
        public int ReturnId { get; set; }
        public int SaleId { get; set; }
        public string CustomerName { get; set; }
        public DateTime ReturnDate { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double RefundAmount { get; set; }
        public string Reason { get; set; }
        public string UserName { get; set; }

        public SaleReturn(int returnId, int saleId, string customerName, DateTime returnDate,
            int productId, string productName, int quantity, double price, double refundAmount,
            string reason, string userName)
        {
            ReturnId = returnId;
            SaleId = saleId;
            CustomerName = customerName;
            ReturnDate = returnDate;
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            Price = price;
            RefundAmount = refundAmount;
            Reason = reason;
            UserName = userName;
        }
    }
}
