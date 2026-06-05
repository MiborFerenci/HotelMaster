using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace HotelMaster.Database
{
    public class DatabaseManager : IDisposable
    {
        private readonly string connectionString;
        private MySqlConnection connection;
        private bool disposed;

        public DatabaseManager()
        {
            connectionString = ConfigurationManager.ConnectionStrings["HotelDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Рядок підключення 'HotelDb' не знайдено в App.config.");
            }

            connection = new MySqlConnection(connectionString);
        }

        public DatabaseManager(string customConnectionString)
        {
            if (string.IsNullOrWhiteSpace(customConnectionString))
            {
                throw new ArgumentException("Рядок підключення не може бути порожнім.", nameof(customConnectionString));
            }

            connectionString = customConnectionString;
            connection = new MySqlConnection(connectionString);
        }

        public string ConnectionString => connectionString;

        public void OpenConnection()
        {
            ThrowIfDisposed();
            if (connection.State != System.Data.ConnectionState.Open)
            {
                connection.Open();
            }
        }

        public void CloseConnection()
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
            }
        }

        public MySqlConnection GetConnection()
        {
            ThrowIfDisposed();
            return connection;
        }

        public MySqlConnection CreateConnection()
        {
            ThrowIfDisposed();
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                return conn.State == System.Data.ConnectionState.Open;
            }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            connection?.Dispose();
            connection = null;
            disposed = true;
        }

        private void ThrowIfDisposed()
        {
            if (disposed)
            {
                throw new ObjectDisposedException(nameof(DatabaseManager));
            }
        }
    }
}
