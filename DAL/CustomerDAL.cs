using System;
using System.Data;
using System.Data.SqlClient;

namespace QuảnLiGaraOTO.DAL
{
    public static class CustomerDAL
    {
        private const string SelectSql = "SELECT Id, Name, Phone, Address FROM Customers";

        public static DataTable GetAll()
        {
            DataTable dt = DataAccessHelper.ExecuteSelect(SelectSql);

            // Cấu hình để DataTable không báo lỗi null khi thêm mới
            if (dt.Columns.Contains("Id"))
            {
                dt.Columns["Id"].AutoIncrement = true;
                dt.Columns["Id"].AutoIncrementSeed = -1; // Bắt đầu từ -1 để phân biệt với ID thật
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
                // Prepare InsertCommand to return newly inserted row so temp IDs are replaced
                da.InsertCommand = new SqlCommand(
                    "INSERT INTO Customers (Name, Phone, Address) VALUES (@Name, @Phone, @Address); " +
                    "SELECT Id, Name, Phone, Address FROM Customers WHERE Id = SCOPE_IDENTITY();",
                    conn);
                da.InsertCommand.Parameters.Add("@Name", SqlDbType.NVarChar, 200, "Name");
                da.InsertCommand.Parameters.Add("@Phone", SqlDbType.NVarChar, 50, "Phone");
                da.InsertCommand.Parameters.Add("@Address", SqlDbType.NVarChar, 500, "Address");
                da.InsertCommand.UpdatedRowSource = UpdateRowSource.FirstReturnedRecord;

                da.UpdateCommand = new SqlCommand("UPDATE Customers SET Name=@Name, Phone=@Phone, Address=@Address WHERE Id=@Id", conn);
                da.UpdateCommand.Parameters.Add("@Name", SqlDbType.NVarChar, 200, "Name");
                da.UpdateCommand.Parameters.Add("@Phone", SqlDbType.NVarChar, 50, "Phone");
                da.UpdateCommand.Parameters.Add("@Address", SqlDbType.NVarChar, 500, "Address");
                var pIdUpd = da.UpdateCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id");
                pIdUpd.SourceVersion = DataRowVersion.Original;

                da.DeleteCommand = new SqlCommand("DELETE FROM Customers WHERE Id=@Id", conn);
                var pIdDel = da.DeleteCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id");
                pIdDel.SourceVersion = DataRowVersion.Original;

                conn.Open();
                da.Update(changes);
            }
        }
    }
}
