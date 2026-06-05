using System;
using System.Collections.Generic;
using HotelMaster.Database;
using HotelMaster.Models;
using MySql.Data.MySqlClient;

namespace HotelMaster.Repositories
{
    public class CategoryRepository : RepositoryBase
    {
        public CategoryRepository(DatabaseManager database) : base(database)
        {
        }

        public int Create(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            if (!category.IsValid())
            {
                throw new InvalidOperationException("Дані категорії некоректні.");
            }

            const string sql = @"
                INSERT INTO Categories (name, description)
                VALUES (@name, @description);";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                AddParameters(command, category);
                command.ExecuteNonQuery();
                int id = GetLastInsertId(connection);
                category.Id = id;
                return id;
            }
        }

        public Category GetById(int id)
        {
            const string sql = "SELECT * FROM Categories WHERE category_id = @id LIMIT 1;";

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

        public List<Category> GetAll()
        {
            const string sql = "SELECT * FROM Categories ORDER BY name;";

            var categories = new List<Category>();
            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    categories.Add(Map(reader));
                }
            }

            return categories;
        }

        public bool Update(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            if (category.Id <= 0 || !category.IsValid())
            {
                throw new InvalidOperationException("Неможливо оновити категорію: некоректний ідентифікатор або дані.");
            }

            const string sql = @"
                UPDATE Categories
                SET name = @name, description = @description
                WHERE category_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", category.Id);
                AddParameters(command, category);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Categories WHERE category_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        private static void AddParameters(MySqlCommand command, Category category)
        {
            command.Parameters.AddWithValue("@name", category.Name);
            command.Parameters.AddWithValue("@description", (object)category.Description ?? DBNull.Value);
        }

        private static Category Map(MySqlDataReader reader)
        {
            return new Category(
                Convert.ToInt32(reader["category_id"]),
                reader["name"].ToString(),
                reader["description"] == DBNull.Value ? null : reader["description"].ToString());
        }
    }
}
