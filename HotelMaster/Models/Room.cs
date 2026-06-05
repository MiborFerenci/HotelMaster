using System;

namespace HotelMaster.Models
{
    public class Room
    {
        public int Id { get; internal set; }
        public string RoomNumber { get; private set; }
        public int CategoryId { get; private set; }
        public RoomStatus Status { get; private set; }
        public decimal Price { get; private set; }

        public bool IsAvailableForBooking => Status == RoomStatus.Available;

        public Room(string roomNumber, int categoryId, decimal price, RoomStatus status = RoomStatus.Available)
        {
            SetRoomNumber(roomNumber);
            SetCategoryId(categoryId);
            SetPrice(price);
            SetStatus(status);
        }

        internal Room(int id, string roomNumber, int categoryId, RoomStatus status, decimal price)
            : this(roomNumber, categoryId, price, status)
        {
            Id = id;
        }

        public void UpdateDetails(string roomNumber, int categoryId, decimal price, RoomStatus status)
        {
            SetRoomNumber(roomNumber);
            SetCategoryId(categoryId);
            SetPrice(price);
            SetStatus(status);
        }

        public void SetStatus(RoomStatus status)
        {
            if (!Enum.IsDefined(typeof(RoomStatus), status))
            {
                throw new ArgumentOutOfRangeException(nameof(status));
            }

            Status = status;
        }

        public decimal CalculateStayCost(int nights)
        {
            if (nights <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nights), "Кількість ночей має бути більше нуля.");
            }

            return Price * nights;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(RoomNumber)
                && CategoryId > 0
                && Price > 0;
        }

        private void SetRoomNumber(string roomNumber)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                throw new ArgumentException("Номер кімнати не може бути порожнім.", nameof(roomNumber));
            }

            RoomNumber = roomNumber.Trim();
        }

        private void SetCategoryId(int categoryId)
        {
            if (categoryId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(categoryId));
            }

            CategoryId = categoryId;
        }

        private void SetPrice(decimal price)
        {
            if (price <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Ціна має бути додатною.");
            }

            Price = price;
        }

        public override string ToString()
        {
            return $"{RoomNumber} ({Status}, {Price:C}/ніч)";
        }
    }
}
