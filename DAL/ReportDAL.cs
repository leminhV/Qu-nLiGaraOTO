using System;
using System.Data;
using System.Data.SqlClient;

namespace QuảnLiGaraOTO.DAL
{
    public static class ReportDAL
    {
        private const string SelectSql = "SELECT TransactionDate AS [Ngày], TicketCount AS [Số phiếu], Revenue AS [Doanh thu], Profit AS [Lợi nhuận] FROM Revenue";

        public static DataTable GetAllRevenue()
        {
            return DataAccessHelper.ExecuteSelect("SELECT * FROM Revenue");
        }

        public static void UpdateRevenueChanges(DataTable changes)
        {
            if (changes == null || changes.Rows.Count == 0) return;

            using (var conn = new SqlConnection(DataAccessHelper.ConnectionString))
            using (var da = new SqlDataAdapter(SelectSql, conn))
            {
                da.InsertCommand = new SqlCommand("INSERT INTO Revenue (TransactionDate, TicketCount, Revenue, Profit) VALUES (@Date, @Ticket, @Revenue, @Profit)", conn);
                var pDateIns = da.InsertCommand.Parameters.Add("@Date", SqlDbType.DateTime, 0, "Ngày");
                var pTicketIns = da.InsertCommand.Parameters.Add("@Ticket", SqlDbType.Int, 0, "Số phiếu");
                var pRevenueIns = da.InsertCommand.Parameters.Add("@Revenue", SqlDbType.Decimal, 0, "Doanh thu");
                pRevenueIns.Precision = 18;
                pRevenueIns.Scale = 2;
                var pProfitIns = da.InsertCommand.Parameters.Add("@Profit", SqlDbType.Decimal, 0, "Lợi nhuận");
                pProfitIns.Precision = 18;
                pProfitIns.Scale = 2;

                da.UpdateCommand = new SqlCommand("UPDATE Revenue SET TicketCount=@Ticket, Revenue=@Revenue, Profit=@Profit WHERE TransactionDate=@Date", conn);
                da.UpdateCommand.Parameters.Add("@Ticket", SqlDbType.Int, 0, "Số phiếu");
                var pRevenueUpd = da.UpdateCommand.Parameters.Add("@Revenue", SqlDbType.Decimal, 0, "Doanh thu");
                pRevenueUpd.Precision = 18;
                pRevenueUpd.Scale = 2;
                var pProfitUpd = da.UpdateCommand.Parameters.Add("@Profit", SqlDbType.Decimal, 0, "Lợi nhuận");
                pProfitUpd.Precision = 18;
                pProfitUpd.Scale = 2;
                var pDateUpd = da.UpdateCommand.Parameters.Add("@Date", SqlDbType.DateTime, 0, "Ngày");
                pDateUpd.SourceVersion = DataRowVersion.Original;

                da.DeleteCommand = new SqlCommand("DELETE FROM Revenue WHERE TransactionDate=@Date", conn);
                var pDateDel = da.DeleteCommand.Parameters.Add("@Date", SqlDbType.DateTime, 0, "Ngày");
                pDateDel.SourceVersion = DataRowVersion.Original;

                conn.Open();
                da.Update(changes);
            }
        }
    }
}
