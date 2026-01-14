using System;
namespace QuảnLiGaraOTO.DTO
{
    public class RevenueRecord
    {
        // Tên thuộc tính phải khớp cột SQL
        public DateTime TransactionDate { get; set; }
        public int TicketCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal Profit { get; set; }
    }
}