using System;
using HotelMaster.Database;
using MySql.Data.MySqlClient;

namespace HotelMaster.Repositories
{
    public abstract class RepositoryBase
    {
        protected readonly DatabaseManager Database;

        protected RepositoryBase(DatabaseManager database)
        {
            Database = database ?? throw new ArgumentNullException(nameof(database));
        }

        protected MySqlConnection OpenConnection()
        {
            var connection = Database.CreateConnection();
            connection.Open();
            return connection;
        }

        protected static int GetLastInsertId(MySqlConnection connection)
        {
            using (var command = new MySqlCommand("SELECT LAST_INSERT_ID();", connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
