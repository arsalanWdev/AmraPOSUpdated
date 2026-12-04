using System;

namespace AmraPOS
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        public string Barcode { get; set; }
        public double PurchasePrice { get; set; }
        public int MinStockLevel { get; set; }

        public Product(int productId, string name, string category, double price, int stock,
            string barcode, double purchasePrice, int minStockLevel)
        {
            ProductId = productId;
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
            Barcode = barcode;
            PurchasePrice = purchasePrice;
            MinStockLevel = minStockLevel;
        }

        public string GetStockStatus()
        {
            if (Stock <= 0)
            {
                return "Out of Stock";
            }

            if (Stock <= MinStockLevel)
            {
                return "Low Stock";
            }

            return "In Stock";
        }

        public double GetStockValue()
        {
            return PurchasePrice * Stock;
        }
    }
}
