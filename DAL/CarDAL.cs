using System;
using System.Data;
using System.Data.SqlClient;

namespace QuảnLiGaraOTO.DAL
{
    public static class CarDAL
    {
        private const string SelectSql = "SELECT Id, LicensePlate, Model, Brand, Color, CustomerId FROM Cars";

        public static DataTable GetAll()
        {
            DataTable dt = DataAccessHelper.ExecuteSelect(SelectSql);

            // Cấu hình ID tự tăng để tránh lỗi NULL trong bộ nhớ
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
                // Thêm SELECT SCOPE_IDENTITY() để lấy ID thực sau khi chèn
                string sqlInsert = @"INSERT INTO Cars (LicensePlate, Model, Brand, Color, CustomerId) 
                             VALUES (@LicensePlate, @Model, @Brand, @Color, @CustomerId);
                             SELECT Id, LicensePlate, Model, Brand, Color, CustomerId FROM Cars WHERE Id = SCOPE_IDENTITY();";

                da.InsertCommand = new SqlCommand(sqlInsert, conn);
                da.InsertCommand.Parameters.Add("@LicensePlate", SqlDbType.NVarChar, 50, "LicensePlate");
                da.InsertCommand.Parameters.Add("@Model", SqlDbType.NVarChar, 200, "Model");
                da.InsertCommand.Parameters.Add("@Brand", SqlDbType.NVarChar, 100, "Brand");
                da.InsertCommand.Parameters.Add("@Color", SqlDbType.NVarChar, 50, "Color");
                da.InsertCommand.Parameters.Add("@CustomerId", SqlDbType.Int, 0, "CustomerId");
                da.InsertCommand.UpdatedRowSource = UpdateRowSource.FirstReturnedRecord;

                // Cập nhật UpdateCommand (đảm bảo đầy đủ cột)
                da.UpdateCommand = new SqlCommand(@"UPDATE Cars SET LicensePlate=@LicensePlate, Model=@Model, 
                                            Brand=@Brand, Color=@Color, CustomerId=@CustomerId WHERE Id=@Id", conn);
                da.UpdateCommand.Parameters.Add("@LicensePlate", SqlDbType.NVarChar, 50, "LicensePlate");
                da.UpdateCommand.Parameters.Add("@Model", SqlDbType.NVarChar, 200, "Model");
                da.UpdateCommand.Parameters.Add("@Brand", SqlDbType.NVarChar, 100, "Brand");
                da.UpdateCommand.Parameters.Add("@Color", SqlDbType.NVarChar, 50, "Color");
                da.UpdateCommand.Parameters.Add("@CustomerId", SqlDbType.Int, 0, "CustomerId");
                da.UpdateCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id").SourceVersion = DataRowVersion.Original;

                // Lệnh Delete
                da.DeleteCommand = new SqlCommand("DELETE FROM Cars WHERE Id=@Id", conn);
                da.DeleteCommand.Parameters.Add("@Id", SqlDbType.Int, 0, "Id").SourceVersion = DataRowVersion.Original;

                da.Update(changes);
            }
        }
    }
}
