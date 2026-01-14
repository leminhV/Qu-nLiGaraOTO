using System;
using System.Data;
using System.Data.SqlClient;

namespace QuảnLiGaraOTO.DAL
{
    public static class InventoryDAL
    {
        private const string SelectSql = "SELECT Id, PartName, Quantity, UnitPrice FROM Inventory";

        public static DataTable GetAll()
        {
            DataTable dt = DataAccessHelper.ExecuteSelect(SelectSql);

            // Configure Id column to auto-increment in-memory so new rows have a temporary id (avoid nulls)
            if (dt.Columns.Contains("Id"))
            {
                dt.Columns["Id"].AutoIncrement = true;
                dt.Columns["Id"].AutoIncrementSeed = -1;
                dt.Columns["Id"].AutoIncrementStep = -1;
                dt.Columns["Id"].AllowDBNull = false;
            }

            return dt;
        }

        public static void UpdateChanges(DataTable changes)
        {
            if (changes == null || changes.Rows.Count == 0) return;

            using (var conn = new SqlConnection(DataAccessHelper.ConnectionString))
            using (var da = new SqlDataAdapter(SelectSql, conn))
            {
                // Make insert return the inserted row so the temporary Id is replaced by DB Id
                string sqlInsert = @"INSERT INTO Inventory (PartName, Quantity, UnitPrice)
                                     VALUES (@PartName, @Quantity, @UnitPrice);
                                     SELECT Id, PartName, Quantity, UnitPrice FROM Inventory WHERE Id = SCOPE_IDENTITY();";

                da.InsertCommand = new SqlCommand(sqlInsert, conn);
                var pInsertPart = da.InsertCommand.Parameters.Add("@PartName", SqlDbType.NVarChar, 200, "PartName");
                var pInsertQty = da.InsertCommand.Parameters.Add("@Quantity", SqlDbType.Int, 0, "Quantity");
                var pInsertPrice = da.InsertCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal, 0, "UnitPrice");
                pInsertPrice.Precision = 18;
                pInsertPrice.Scale = 2;
                da.InsertCommand.UpdatedRowSource = UpdateRowSource.FirstReturnedRecord;

                da.UpdateCommand = new SqlCommand("UPDATE Inventory SET PartName=@PartName, Quantity=@Quantity, UnitPrice=@UnitPrice WHERE Id=@Id", conn);
                var pUpdPart = da.UpdateCommand.Parameters.Add("@PartName", SqlDbType.NVarChar, 200, "PartName");
                var pUpdQty = da.UpdateCommand.Parameters.Add("@Quantity", SqlDbType.Int, 0, "Quantity");
                var pUpdPrice = da.UpdateCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal, 0, "UnitPrice");
                pUpdPrice.Precision = 18;
                pUpdPrice.Scale = 2;
                var pIdUpd = da.UpdateCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id");
                pIdUpd.SourceVersion = DataRowVersion.Original;

                da.DeleteCommand = new SqlCommand("DELETE FROM Inventory WHERE Id=@Id", conn);
                var pIdDel = da.DeleteCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id");
                pIdDel.SourceVersion = DataRowVersion.Original;

                conn.Open();
                da.Update(changes);
            }
        }
    }
}
