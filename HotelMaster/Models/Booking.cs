using System;

namespace HotelMaster.Models
{
    public class Booking
    {
        public int Id { get; internal set; }
        public int RoomId { get; private set; }
        public int GuestId { get; private set; }
        public DateTime CheckInDate { get; private set; }
        public DateTime CheckOutDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public BookingStatus Status { get; private set; }

        public int Nights => (CheckOutDate - CheckInDate).Days;

        public Booking(int roomId, int guestId, DateTime checkInDate, DateTime checkOutDate, decimal totalAmount, BookingStatus status = BookingStatus.Reserved)
        {
            SetRoomId(roomId);
            SetGuestId(guestId);
            SetDates(checkInDate, checkOutDate);
            SetTotalAmount(totalAmount);
            SetStatus(status);
        }

        internal Booking(int id, int roomId, int guestId, DateTime checkInDate, DateTime checkOutDate, decimal totalAmount, BookingStatus status)
            : this(roomId, guestId, checkInDate, checkOutDate, totalAmount, status)
        {
            Id = id;
        }

        public void Reschedule(DateTime checkInDate, DateTime checkOutDate, decimal newTotalAmount)
        {
            if (Status == BookingStatus.Cancelled || Status == BookingStatus.Completed)
            {
                throw new InvalidOperationException("Неможливо змінити дати скасованого або завершеного бронювання.");
            }

            SetDates(checkInDate, checkOutDate);
            SetTotalAmount(newTotalAmount);
        }

        public void UpdateAssignment(int roomId, int guestId)
        {
            if (Status == BookingStatus.Cancelled || Status == BookingStatus.Completed)
            {
                throw new InvalidOperationException("Неможливо змінити номер або гостя для завершеного/скасованого бронювання.");
            }

            SetRoomId(roomId);
            SetGuestId(guestId);
        }

        public void Confirm()
        {
            if (Status != BookingStatus.Reserved)
            {
                throw new InvalidOperationException("Підтвердити можна лише зарезервоване бронювання.");
            }

            Status = BookingStatus.Confirmed;
        }

        public void Cancel()
        {
            if (Status == BookingStatus.Completed)
            {
                throw new InvalidOperationException("Завершене бронювання не можна скасувати.");
            }

            Status = BookingStatus.Cancelled;
        }

        public void Complete()
        {
            if (Status != BookingStatus.Confirmed)
            {
                throw new InvalidOperationException("Завершити можна лише підтверджене бронювання.");
            }

            Status = BookingStatus.Completed;
        }

        public static int CalculateNights(DateTime checkIn, DateTime checkOut)
        {
            int nights = (checkOut - checkIn).Days;
            if (nights <= 0)
            {
                throw new ArgumentException("Дата виїзду має бути пізніше дати заїзду.");
            }

            return nights;
        }

        public static decimal CalculateTotal(Room room, DateTime checkIn, DateTime checkOut)
        {
            if (room == null)
            {
                throw new ArgumentNullException(nameof(room));
            }

            return room.CalculateStayCost(CalculateNights(checkIn, checkOut));
        }

        public bool Overlaps(DateTime checkIn, DateTime checkOut)
        {
            return CheckInDate < checkOut && checkIn < CheckOutDate;
        }

        public bool IsActive()
        {
            return Status == BookingStatus.Reserved || Status == BookingStatus.Confirmed;
        }

        public bool IsValid()
        {
            return RoomId > 0
                && GuestId > 0
                && Nights > 0
                && TotalAmount > 0;
        }

        private void SetRoomId(int roomId)
        {
            if (roomId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(roomId));
            }

            RoomId = roomId;
        }

        private void SetGuestId(int guestId)
        {
            if (guestId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(guestId));
            }

            GuestId = guestId;
        }

        private void SetDates(DateTime checkInDate, DateTime checkOutDate)
        {
            checkInDate = checkInDate.Date;
            checkOutDate = checkOutDate.Date;

            if (checkOutDate <= checkInDate)
            {
                throw new ArgumentException("Дата виїзду має бути пізніше дати заїзду.");
            }

            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
        }

        private void SetTotalAmount(decimal totalAmount)
        {
            if (totalAmount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalAmount), "Загальна сума має бути додатною.");
            }

            TotalAmount = totalAmount;
        }

        private void SetStatus(BookingStatus status)
        {
            if (!Enum.IsDefined(typeof(BookingStatus), status))
            {
                throw new ArgumentOutOfRangeException(nameof(status));
            }

            Status = status;
        }

        public override string ToString()
        {
            return $"Бронювання #{Id}: кімната {RoomId}, гість {GuestId}, {CheckInDate:d} — {CheckOutDate:d}, {TotalAmount:C}";
        }
    }
}
