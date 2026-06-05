using System;
using HotelMaster.Models;

namespace HotelMaster.Helpers
{
    public static class EnumHelper
    {
        public static T Parse<T>(string value, T fallback = default(T)) where T : struct
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return fallback;
            }

            value = value.Trim();

            if (typeof(T) == typeof(UserRole))
            {
                return (T)(object)ParseUserRole(value, (UserRole)(object)fallback);
            }

            if (string.Equals(value, "None", StringComparison.OrdinalIgnoreCase))
            {
                return fallback;
            }

            T parsed;
            if (Enum.TryParse(value, true, out parsed))
            {
                return parsed;
            }

            throw new ArgumentException(
                string.Format("Невідоме значення «{0}» для {1}.", value, typeof(T).Name));
        }

        private static UserRole ParseUserRole(string value, UserRole fallback)
        {
            if (string.Equals(value, "None", StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, "null", StringComparison.OrdinalIgnoreCase))
            {
                return fallback == default(UserRole) ? UserRole.Receptionist : fallback;
            }

            if (string.Equals(value, "Reception", StringComparison.OrdinalIgnoreCase))
            {
                return UserRole.Receptionist;
            }

            UserRole role;
            if (Enum.TryParse(value, true, out role))
            {
                return role;
            }

            throw new ArgumentException(
                string.Format("Невідома роль «{0}». Очікується Admin або Receptionist.", value));
        }
    }
}
