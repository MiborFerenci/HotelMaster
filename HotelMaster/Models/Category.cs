using System;

namespace HotelMaster.Models
{
    public class Category
    {
        public int Id { get; internal set; }
        public string Name { get; private set; }
        public string Description { get; private set; }

        public Category(string name, string description = null)
        {
            SetName(name);
            Description = NormalizeOptional(description);
        }

        internal Category(int id, string name, string description)
            : this(name, description)
        {
            Id = id;
        }

        public void UpdateDetails(string name, string description = null)
        {
            SetName(name);
            Description = NormalizeOptional(description);
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name);
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Назва категорії не може бути порожньою.", nameof(name));
            }

            Name = name.Trim();
        }

        private static string NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
