using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVien
{
    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.Windows.Forms;

    namespace QuanLyThuVien
    {
        internal class MyDataTable : DataTable
        {
            SqlConnection connection;
            SqlDataAdapter adapter;
            SqlCommand command;

            public string ConnectionString()
            {
                SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder();

                builder["Server"] = @".\SQL2017EXPRESS"; // Sửa từ @"." thành @".\SQL2017EXPRESS"
                builder["Database"] = "QuanLyThuVien";
                builder["Integrated Security"] = "True";
                builder["TrustServerCertificate"] = "True";

                return builder.ConnectionString;
            }

            public bool OpenConnection()
            {
                try
                {
                    if (connection == null)
                        connection = new SqlConnection(ConnectionString());

                    if (connection.State == ConnectionState.Closed)
                        connection.Open();

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Database: " + ex.Message);
                    return false;
                }
            }

            public void Fill(SqlCommand selectCommand)
            {
                try
                {
                    if (connection == null ||
                        connection.State != ConnectionState.Open)
                    {
                        if (!OpenConnection()) return;
                    }

                    command = selectCommand;
                    command.Connection = connection;

                    adapter = new SqlDataAdapter();
                    adapter.SelectCommand = command;

                    this.Clear();
                    adapter.Fill(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi truy vấn: " + ex.Message);
                }
            }

            public int Update(SqlCommand sqlCommand)
            {
                int result = 0;
                SqlTransaction transaction = null;

                try
                {
                    if (connection == null ||
                        connection.State != ConnectionState.Open)
                    {
                        if (!OpenConnection()) return 0;
                    }

                    transaction = connection.BeginTransaction();

                    sqlCommand.Connection = connection;
                    sqlCommand.Transaction = transaction;

                    result = sqlCommand.ExecuteNonQuery();

                    transaction.Commit();
                    this.AcceptChanges();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();

                    MessageBox.Show("Lỗi truy vấn: " + ex.Message);
                }

                return result;
            }
        }
    }
}
