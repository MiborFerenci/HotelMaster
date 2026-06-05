using System;
using System.Collections.Generic;
using HotelMaster.Database;
using HotelMaster.Models;
using HotelMaster.Helpers;
using MySql.Data.MySqlClient;

namespace HotelMaster.Repositories
{
    public class RoomRepository : RepositoryBase
    {
        public RoomRepository(DatabaseManager database) : base(database)
        {
        }

        public int Create(Room room)
        {
            if (room == null)
            {
                throw new ArgumentNullException(nameof(room));
            }

            if (!room.IsValid())
            {
                throw new InvalidOperationException("Дані кімнати некоректні.");
            }

            const string sql = @"
                INSERT INTO Rooms (room_number, category_id, status, price)
                VALUES (@roomNumber, @categoryId, @status, @price);";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                AddParameters(command, room);
                command.ExecuteNonQuery();
                int id = GetLastInsertId(connection);
                room.Id = id;
                return id;
            }
        }

        public Room GetById(int id)
        {
            const string sql = "SELECT * FROM Rooms WHERE room_id = @id LIMIT 1;";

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

        public Room GetByRoomNumber(string roomNumber)
        {
            const string sql = "SELECT * FROM Rooms WHERE room_number = @roomNumber LIMIT 1;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@roomNumber", roomNumber?.Trim());
                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public List<Room> GetAll()
        {
            const string sql = "SELECT * FROM Rooms ORDER BY room_number;";

            return ReadList(sql);
        }

        public List<Room> GetByCategoryId(int categoryId)
        {
            const string sql = "SELECT * FROM Rooms WHERE category_id = @categoryId ORDER BY room_number;";

            return ReadList(sql, new MySqlParameter("@categoryId", categoryId));
        }

        public List<Room> GetAvailable()
        {
            const string sql = "SELECT * FROM Rooms WHERE status = 'Available' ORDER BY room_number;";

            return ReadList(sql);
        }

        public bool Update(Room room)
        {
            if (room == null)
            {
                throw new ArgumentNullException(nameof(room));
            }

            if (room.Id <= 0 || !room.IsValid())
            {
                throw new InvalidOperationException("Неможливо оновити кімнату: некоректний ідентифікатор або дані.");
            }

            const string sql = @"
                UPDATE Rooms
                SET room_number = @roomNumber,
                    category_id = @categoryId,
                    status = @status,
                    price = @price
                WHERE room_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", room.Id);
                AddParameters(command, room);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Rooms WHERE room_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        private List<Room> ReadList(string sql, params MySqlParameter[] parameters)
        {
            var rooms = new List<Room>();
            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rooms.Add(Map(reader));
                    }
                }
            }

            return rooms;
        }

        private static void AddParameters(MySqlCommand command, Room room)
        {
            command.Parameters.AddWithValue("@roomNumber", room.RoomNumber);
            command.Parameters.AddWithValue("@categoryId", room.CategoryId);
            command.Parameters.AddWithValue("@status", room.Status.ToString());
            command.Parameters.AddWithValue("@price", room.Price);
        }

        private static Room Map(MySqlDataReader reader)
        {
            return new Room(
                Convert.ToInt32(reader["room_id"]),
                reader["room_number"].ToString(),
                Convert.ToInt32(reader["category_id"]),
                EnumHelper.Parse<RoomStatus>(reader["status"]?.ToString(), RoomStatus.Available),
                Convert.ToDecimal(reader["price"]));
        }
    }
}
