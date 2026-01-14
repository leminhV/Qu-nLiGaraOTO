using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuảnLiGaraOTO.DAL;
using QuảnLiGaraOTO.DTO;

namespace QuảnLiGaraOTO.BLL
{
    public class ReportBLL
    {
        private DataTable _table;
        public void Load()
        {
            _table = ReportDAL.GetAllRevenue();
            if (_table.Columns.Contains("TransactionDate"))
            {
                _table.PrimaryKey = new[] { _table.Columns["TransactionDate"] };
            }
        }
        
        public IEnumerable<RevenueRecord> Query(DateTime from, DateTime to)
        {
            if (_table == null) Load();
            var filtered = _table.AsEnumerable()
                .Where(r => r.Field<DateTime>("Ngày") >= from.Date && r.Field<DateTime>("Ngày") <= to.Date)
                .OrderBy(r => r.Field<DateTime>("Ngày"));
            return filtered.Select(r => new RevenueRecord
            {
                TransactionDate = r.Field<DateTime>("Ngày"),
                TicketCount = r.Field<int>("Số phiếu"),
                Revenue = r.Field<decimal>("Doanh thu"),
                Profit = r.Field<decimal>("Lợi nhuận")
            });
        }

        public void Add(RevenueRecord rec)
        {
            if (_table == null) Load();
            var row = _table.NewRow();
            row["Ngày"] = rec.TransactionDate;
            row["Số phiếu"] = rec.TicketCount;
            row["Doanh thu"] = rec.Revenue;
            row["Lợi nhuận"] = rec.Profit;
            _table.Rows.Add(row);
        }

        public void Update(RevenueRecord rec)
        {
            if (_table == null) Load();
            var row = _table.Rows.Find(rec.TransactionDate);
            if (row == null) return;
            row["Số phiếu"] = rec.TicketCount;
            row["Doanh thu"] = rec.Revenue;
            row["Lợi nhuận"] = rec.Profit;
        }

        public void Delete(DateTime date) { if (_table == null) Load(); var row = _table.Rows.Find(date); row?.Delete(); }
        public void SaveChanges() { if (_table == null) return; var changes = _table.GetChanges(); ReportDAL.UpdateRevenueChanges(changes); _table.AcceptChanges(); }
        public DataTable GetTable() { if (_table == null) Load(); return _table; }
    }
}
