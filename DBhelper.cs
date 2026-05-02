using System;
using System.Data;
using System.Data.SqlClient;

namespace FastSocietyManagementSystem
{
    class DBHelper
    {
        private string connectionString = @"Data Source=DESKTOP-425ALTB\SQLEXPRESS;Initial Catalog=""FAST SOCIETY DATABASE"";Integrated Security=True;Encrypt=False;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public DataTable ExecuteQuery(string query)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int ExecuteNonQuery(string query)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}