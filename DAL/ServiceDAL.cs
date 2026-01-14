using System;
using System.Data;
using System.Data.SqlClient;

namespace QuảnLiGaraOTO.DAL
{
    public static class ServiceDAL
    {
        private const string SelectSql = "SELECT Id, CarId, Description, ServiceDate, Cost FROM Services";

        public static DataTable GetAll()
        {
            return DataAccessHelper.ExecuteSelect(SelectSql);
        }

        public static void UpdateChanges(DataTable changes)
        {
            if (changes == null || changes.Rows.Count == 0) return;

            using (var conn = new SqlConnection(DataAccessHelper.ConnectionString))
            using (var da = new SqlDataAdapter(SelectSql, conn))
            {
                da.InsertCommand = new SqlCommand("INSERT INTO Services (CarId, Description, ServiceDate, Cost) VALUES (@CarId, @Description, @ServiceDate, @Cost)", conn);
                da.InsertCommand.Parameters.Add("@CarId", SqlDbType.Int, 0, "CarId");
                da.InsertCommand.Parameters.Add("@Description", SqlDbType.NVarChar, 1000, "Description");
                da.InsertCommand.Parameters.Add("@ServiceDate", SqlDbType.DateTime, 0, "ServiceDate");
                var pInsertCost = da.InsertCommand.Parameters.Add("@Cost", SqlDbType.Decimal, 0, "Cost");
                pInsertCost.Precision = 18;
                pInsertCost.Scale = 2;

                da.UpdateCommand = new SqlCommand("UPDATE Services SET CarId=@CarId, Description=@Description, ServiceDate=@ServiceDate, Cost=@Cost WHERE Id=@Id", conn);
                da.UpdateCommand.Parameters.Add("@CarId", SqlDbType.Int, 0, "CarId");
                da.UpdateCommand.Parameters.Add("@Description", SqlDbType.NVarChar, 1000, "Description");
                da.UpdateCommand.Parameters.Add("@ServiceDate", SqlDbType.DateTime, 0, "ServiceDate");
                var pUpdCost = da.UpdateCommand.Parameters.Add("@Cost", SqlDbType.Decimal, 0, "Cost");
                pUpdCost.Precision = 18;
                pUpdCost.Scale = 2;
                var pIdUpd = da.UpdateCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id");
                pIdUpd.SourceVersion = DataRowVersion.Original;

                da.DeleteCommand = new SqlCommand("DELETE FROM Services WHERE Id=@Id", conn);
                var pIdDel = da.DeleteCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id");
                pIdDel.SourceVersion = DataRowVersion.Original;

                conn.Open();
                da.Update(changes);
            }
        }
    }
}
