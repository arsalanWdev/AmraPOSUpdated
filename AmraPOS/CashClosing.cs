using System;

namespace AmraPOS
{
    public class CashClosing
    {
        public int ClosingId { get; set; }
        public DateTime ClosingDate { get; set; }
        public string UserName { get; set; }
        public double OpeningCash { get; set; }
        public double CashSales { get; set; }
        public double RefundTotal { get; set; }
        public double ExpectedCash { get; set; }
        public double ActualCash { get; set; }
        public double Difference { get; set; }

        public CashClosing(int closingId, DateTime closingDate, string userName)
        {
            ClosingId = closingId;
            ClosingDate = closingDate;
            UserName = userName;
        }
    }
}
