using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public static class DBConnection
    {
        private static string _connectionString = string.Empty;

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    try
                    {
                        var setting = ConfigurationManager.ConnectionStrings["BilliardsDBConn"];
                        if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                        {
                            _connectionString = setting.ConnectionString;
                        }
                    }
                    catch
                    {
                    }

                    if (string.IsNullOrEmpty(_connectionString))
                    {
                        _connectionString = @"Server=(localdb)\mssqllocaldb;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;";
                    }
                }
                return _connectionString;
            }
            set => _connectionString = value;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                message = $"Đã kết nối CSDL {conn.Database} ({conn.DataSource})";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Lỗi kết nối CSDL: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Mô hình dữ liệu ngắt kết nối (Disconnected Model) dùng SqlDataAdapter + DataTable.
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(query, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteScalar();
        }
    }
}
