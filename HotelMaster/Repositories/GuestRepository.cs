using System;
using System.Collections.Generic;
using HotelMaster.Database;
using HotelMaster.Models;
using MySql.Data.MySqlClient;

namespace HotelMaster.Repositories
{
    public class GuestRepository : RepositoryBase
    {
        public GuestRepository(DatabaseManager database) : base(database)
        {
        }

        public int Create(Guest guest)
        {
            if (guest == null)
            {
                throw new ArgumentNullException(nameof(guest));
            }

            if (!guest.IsValid())
            {
                throw new InvalidOperationException("Дані гостя некоректні.");
            }

            const string sql = @"
                INSERT INTO Guests (full_name, passport_data, phone, email)
                VALUES (@fullName, @passportData, @phone, @email);";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                AddParameters(command, guest);
                command.ExecuteNonQuery();
                int id = GetLastInsertId(connection);
                guest.Id = id;
                return id;
            }
        }

        public Guest GetById(int id)
        {
            const string sql = "SELECT * FROM Guests WHERE guest_id = @id LIMIT 1;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public Guest GetByPhone(string phone)
        {
            const string sql = "SELECT * FROM Guests WHERE phone = @phone LIMIT 1;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@phone", phone?.Trim());
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public List<Guest> GetAll()
        {
            const string sql = "SELECT * FROM Guests ORDER BY full_name;";

            var guests = new List<Guest>();
            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    guests.Add(Map(reader));
                }
            }

            return guests;
        }

        public bool Update(Guest guest)
        {
            if (guest == null)
            {
                throw new ArgumentNullException(nameof(guest));
            }

            if (guest.Id <= 0 || !guest.IsValid())
            {
                throw new InvalidOperationException("Неможливо оновити гостя: некоректний ідентифікатор або дані.");
            }

            const string sql = @"
                UPDATE Guests
                SET full_name = @fullName,
                    passport_data = @passportData,
                    phone = @phone,
                    email = @email
                WHERE guest_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", guest.Id);
                AddParameters(command, guest);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Guests WHERE guest_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        private static void AddParameters(MySqlCommand command, Guest guest)
        {
            command.Parameters.AddWithValue("@fullName", guest.FullName);
            command.Parameters.AddWithValue("@passportData", (object)guest.PassportData ?? DBNull.Value);
            command.Parameters.AddWithValue("@phone", guest.Phone);
            command.Parameters.AddWithValue("@email", (object)guest.Email ?? DBNull.Value);
        }

        private static Guest Map(MySqlDataReader reader)
        {
            return new Guest(
                Convert.ToInt32(reader["guest_id"]),
                reader["full_name"].ToString(),
                reader["passport_data"] == DBNull.Value ? null : reader["passport_data"].ToString(),
                reader["phone"].ToString(),
                reader["email"] == DBNull.Value ? null : reader["email"].ToString());
        }
    }
}
