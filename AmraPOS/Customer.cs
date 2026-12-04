using System;

namespace AmraPOS
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int PointsRedeemed { get; set; }

        public Customer(int customerId, string name, string phone, string address)
        {
            CustomerId = customerId;
            Name = name;
            Phone = phone;
            Address = address;
            PointsRedeemed = 0;
        }

        public Customer(int customerId, string name, string phone, string address, int pointsRedeemed)
        {
            CustomerId = customerId;
            Name = name;
            Phone = phone;
            Address = address;
            PointsRedeemed = pointsRedeemed;
        }
    }
}
