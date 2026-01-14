csharp DAL\DataAccess.cs
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Qu?nLiGaraOTO.DAL
{
    public static class DataAccess
    {
        private static string ConnectionString => ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        // Load all revenue rows once (client will filter in-memory with LINQ)
        public static DataTable GetRevenueData()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT TransactionDate AS [Ngày], TicketCount AS [S? phi?u], Revenue AS [Doanh thu], Profit AS [L?i nhu?n] FROM Revenue", conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        // Apply only changed rows (insert/update/delete) from client DataTable
        public static void UpdateRevenueChanges(DataTable changes)
        {
            if (changes == null || changes.Rows.Count == 0) return;

            using (var conn = new SqlConnection(ConnectionString))
            using (var da = new SqlDataAdapter("SELECT TransactionDate AS [Ngày], TicketCount AS [S? phi?u], Revenue AS [Doanh thu], Profit AS [L?i nhu?n] FROM Revenue", conn))
            {
                da.InsertCommand = new SqlCommand("INSERT INTO Revenue (TransactionDate, TicketCount, Revenue, Profit) VALUES (@Date, @Ticket, @Revenue, @Profit)", conn);
                da.UpdateCommand = new SqlCommand("UPDATE Revenue SET TicketCount = @Ticket, Revenue = @Revenue, Profit = @Profit WHERE TransactionDate = @Date", conn);
                da.DeleteCommand = new SqlCommand("DELETE FROM Revenue WHERE TransactionDate = @Date", conn);

                da.InsertCommand.Parameters.Add("@Date", SqlDbType.DateTime, 0, "Ngày");
                da.InsertCommand.Parameters.Add("@Ticket", SqlDbType.Int, 0, "S? phi?u");
                da.InsertCommand.Parameters.Add("@Revenue", SqlDbType.Decimal, 0, "Doanh thu");
                da.InsertCommand.Parameters.Add("@Profit", SqlDbType.Decimal, 0, "L?i nhu?n");

                da.UpdateCommand.Parameters.Add("@Ticket", SqlDbType.Int, 0, "S? phi?u");
                da.UpdateCommand.Parameters.Add("@Revenue", SqlDbType.Decimal, 0, "Doanh thu");
                da.UpdateCommand.Parameters.Add("@Profit", SqlDbType.Decimal, 0, "L?i nhu?n");
                var pDateUpdate = da.UpdateCommand.Parameters.Add("@Date", SqlDbType.DateTime, 0, "Ngày");
                pDateUpdate.SourceVersion = DataRowVersion.Original;

                var pDateDelete = da.DeleteCommand.Parameters.Add("@Date", SqlDbType.DateTime, 0, "Ngày");
                pDateDelete.SourceVersion = DataRowVersion.Original;

                conn.Open();
                da.Update(changes);
            }
        }
    }
}