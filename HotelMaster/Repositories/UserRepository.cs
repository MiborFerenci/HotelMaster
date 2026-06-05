using System;
using System.Collections.Generic;
using HotelMaster.Database;
using HotelMaster.Models;
using HotelMaster.Helpers;
using MySql.Data.MySqlClient;

namespace HotelMaster.Repositories
{
    public class UserRepository : RepositoryBase
    {
        public UserRepository(DatabaseManager database) : base(database)
        {
        }

        public int Create(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            if (!user.IsValid())
            {
                throw new InvalidOperationException("Дані користувача некоректні.");
            }

            const string sql = @"
                INSERT INTO Users (username, password_hash, role)
                VALUES (@username, @passwordHash, @role);";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                AddParameters(command, user);
                command.ExecuteNonQuery();
                int id = GetLastInsertId(connection);
                user.Id = id;
                return id;
            }
        }

        public User GetById(int id)
        {
            const string sql = "SELECT * FROM Users WHERE user_id = @id LIMIT 1;";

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

        public User GetByUsername(string username)
        {
            const string sql = "SELECT * FROM Users WHERE username = @username LIMIT 1;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@username", username?.Trim());
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public List<User> GetAll()
        {
            const string sql = "SELECT * FROM Users ORDER BY username;";

            var users = new List<User>();
            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(Map(reader));
                }
            }

            return users;
        }

        public bool Update(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            if (user.Id <= 0 || !user.IsValid())
            {
                throw new InvalidOperationException("Неможливо оновити користувача: некоректний ідентифікатор або дані.");
            }

            const string sql = @"
                UPDATE Users
                SET username = @username,
                    password_hash = @passwordHash,
                    role = @role
                WHERE user_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", user.Id);
                AddParameters(command, user);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Users WHERE user_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Authenticate(string username, string passwordHash)
        {
            User user = GetByUsername(username);
            return user != null && user.PasswordHash == passwordHash;
        }

        private static void AddParameters(MySqlCommand command, User user)
        {
            command.Parameters.AddWithValue("@username", user.Username);
            command.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
            command.Parameters.AddWithValue("@role", user.Role.ToString());
        }

        private static User Map(MySqlDataReader reader)
        {
            string username = reader["username"].ToString();
            string roleRaw = reader["role"]?.ToString();
            UserRole role = ResolveUserRole(username, roleRaw);

            return new User(
                Convert.ToInt32(reader["user_id"]),
                username,
                reader["password_hash"].ToString(),
                role);
        }

        private static UserRole ResolveUserRole(string username, string roleRaw)
        {
            if (Enum.TryParse<UserRole>(roleRaw, true, out UserRole parsedRole))
            {
                if (Enum.IsDefined(typeof(UserRole), parsedRole))
                {
                    return parsedRole;
                }
            }

            if (string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return UserRole.Admin;
            }

            return UserRole.Receptionist;
        }
    }
}
