using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuảnLiGaraOTO.DAL;

namespace QuảnLiGaraOTO
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Validate DB connectivity early to avoid exceptions during control load
            try
            {
                using (var conn = new SqlConnection(DataAccessHelper.ConnectionString))
                {
                    conn.Open();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot connect to the database. Please check your connection string in App.config and ensure the SQL Server instance is running.\n\n" +
                    "Details: " + ex.Message,
                    "Database connection error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new frmDangNhap());
        }
    }
}
