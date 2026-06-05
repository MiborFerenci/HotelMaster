using System;
using System.Collections.Generic;
using HotelMaster.Database;
using HotelMaster.Helpers;
using HotelMaster.Models;
using MySql.Data.MySqlClient;

namespace HotelMaster.Repositories
{
    public class BookingRepository : RepositoryBase
    {
        private readonly RoomRepository roomRepository;

        public BookingRepository(DatabaseManager database, RoomRepository roomRepository = null)
            : base(database)
        {
            this.roomRepository = roomRepository ?? new RoomRepository(database);
        }

        public int Create(Booking booking)
        {
            if (booking == null)
            {
                throw new ArgumentNullException(nameof(booking));
            }

            if (!booking.IsValid())
            {
                throw new InvalidOperationException("Дані бронювання некоректні.");
            }

            ValidateRoomAndAvailability(booking);

            const string sql = @"
                INSERT INTO Bookings (guest_id, room_id, check_in_date, check_out_date, total_amount, status)
                VALUES (@guestId, @roomId, @checkIn, @checkOut, @totalAmount, @status);";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                AddParameters(command, booking);
                command.ExecuteNonQuery();
                int id = GetLastInsertId(connection);
                booking.Id = id;
                return id;
            }
        }

        public Booking GetById(int id)
        {
            const string sql = "SELECT * FROM Bookings WHERE booking_id = @id LIMIT 1;";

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

        public List<Booking> GetAll()
        {
            const string sql = "SELECT * FROM Bookings ORDER BY check_in_date DESC;";

            return ReadList(sql);
        }

        public List<Booking> GetByGuestId(int guestId)
        {
            const string sql = "SELECT * FROM Bookings WHERE guest_id = @guestId ORDER BY check_in_date DESC;";

            return ReadList(sql, new MySqlParameter("@guestId", guestId));
        }

        public List<Booking> GetByRoomId(int roomId)
        {
            const string sql = "SELECT * FROM Bookings WHERE room_id = @roomId ORDER BY check_in_date DESC;";

            return ReadList(sql, new MySqlParameter("@roomId", roomId));
        }

        public List<Booking> GetActiveByRoomId(int roomId)
        {
            const string sql = @"
                SELECT * FROM Bookings
                WHERE room_id = @roomId
                  AND status IN ('Reserved', 'Confirmed')
                ORDER BY check_in_date;";

            return ReadList(sql, new MySqlParameter("@roomId", roomId));
        }

        public bool Update(Booking booking)
        {
            if (booking == null)
            {
                throw new ArgumentNullException(nameof(booking));
            }

            if (booking.Id <= 0 || !booking.IsValid())
            {
                throw new InvalidOperationException("Неможливо оновити бронювання: некоректний ідентифікатор або дані.");
            }

            if (HasOverlappingBooking(booking.RoomId, booking.CheckInDate, booking.CheckOutDate, booking.Id))
            {
                throw new InvalidOperationException("Кімната вже заброньована на обрані дати.");
            }

            const string sql = @"
                UPDATE Bookings
                SET guest_id = @guestId,
                    room_id = @roomId,
                    check_in_date = @checkIn,
                    check_out_date = @checkOut,
                    total_amount = @totalAmount,
                    status = @status
                WHERE booking_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", booking.Id);
                AddParameters(command, booking);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Bookings WHERE booking_id = @id;";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool HasOverlappingBooking(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            const string sql = @"
                SELECT COUNT(*) FROM Bookings
                WHERE room_id = @roomId
                  AND status IN ('Reserved', 'Confirmed')
                  AND check_in_date < @checkOut
                  AND check_out_date > @checkIn
                  AND (@excludeId IS NULL OR booking_id <> @excludeId);";

            using (var connection = OpenConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@roomId", roomId);
                command.Parameters.AddWithValue("@checkIn", checkIn.Date);
                command.Parameters.AddWithValue("@checkOut", checkOut.Date);
                command.Parameters.AddWithValue("@excludeId", excludeBookingId.HasValue ? (object)excludeBookingId.Value : DBNull.Value);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private void ValidateRoomAndAvailability(Booking booking)
        {
            Room room = roomRepository.GetById(booking.RoomId);
            if (room == null)
            {
                throw new InvalidOperationException("Кімнату не знайдено.");
            }

            if (!room.IsAvailableForBooking)
            {
                throw new InvalidOperationException($"Кімната недоступна для бронювання (статус: {room.Status}).");
            }

            if (HasOverlappingBooking(booking.RoomId, booking.CheckInDate, booking.CheckOutDate))
            {
                throw new InvalidOperationException("Кімната вже заброньована на обрані дати.");
            }
        }

        private List<Booking> ReadList(string sql, params MySqlParameter[] parameters)
        {
            var bookings = new List<Booking>();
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
                        bookings.Add(Map(reader));
                    }
                }
            }

            return bookings;
        }

        private static void AddParameters(MySqlCommand command, Booking booking)
        {
            command.Parameters.AddWithValue("@guestId", booking.GuestId);
            command.Parameters.AddWithValue("@roomId", booking.RoomId);
            command.Parameters.AddWithValue("@checkIn", booking.CheckInDate);
            command.Parameters.AddWithValue("@checkOut", booking.CheckOutDate);
            command.Parameters.AddWithValue("@totalAmount", booking.TotalAmount);
            command.Parameters.AddWithValue("@status", booking.Status.ToString());
        }

        private static Booking Map(MySqlDataReader reader)
        {
            return new Booking(
                Convert.ToInt32(reader["booking_id"]),
                Convert.ToInt32(reader["room_id"]),
                Convert.ToInt32(reader["guest_id"]),
                Convert.ToDateTime(reader["check_in_date"]),
                Convert.ToDateTime(reader["check_out_date"]),
                Convert.ToDecimal(reader["total_amount"]),
                EnumHelper.Parse<BookingStatus>(reader["status"]?.ToString(), BookingStatus.Reserved));
        }
    }
}
