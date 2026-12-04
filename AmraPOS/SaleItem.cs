using System;

namespace AmraPOS
{
    public class SaleItem
    {
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double Total { get; set; }

        public SaleItem(int productId, string productName, double price, int quantity, double total)
        {
            SaleId = 0;
            ProductId = productId;
            ProductName = productName;
            Price = price;
            Quantity = quantity;
            Total = total;
        }
    }
}
