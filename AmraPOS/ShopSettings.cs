using System;

namespace AmraPOS
{
    public class ShopSettings
    {
        public string ShopName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Currency { get; set; }
        public string ReceiptFooter { get; set; }
        public ShopSettings()
        {
            ShopName = "Amra POS Shop";
            Address = "Main Bazaar, Karachi";
            Phone = "03001234567";
            Currency = "PKR";
            ReceiptFooter = "Thank you! Please visit again";
        }
    }
}
