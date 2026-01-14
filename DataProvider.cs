using System.Data;
using System.Data.SqlClient;

namespace QuảnLiGaraOTO.DAL
{
    public class DataProvider
    {
        // Chuỗi kết nối dựa trên thông tin SQL Server của bạn
        private string connectionString = @"Data Source=ADMIN-PC\LEVANMINH;Initial Catalog=GaraOto;Integrated Security=True";

        // Hàm thực thi câu lệnh SELECT và trả về một DataTable
        public DataTable ExecuteQuery(string query)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
                connection.Close();
            }
            return data;
        }

        // Hàm thực thi câu lệnh INSERT, UPDATE, DELETE (Trả về số dòng bị ảnh hưởng)
        public int ExecuteNonQuery(string query)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                data = command.ExecuteNonQuery();
                connection.Close();
            }
            return data;
        }
    }
}
