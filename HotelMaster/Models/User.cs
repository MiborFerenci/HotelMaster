using System;

namespace HotelMaster.Models
{
    public class User
    {
        public int Id { get; internal set; }
        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        public UserRole Role { get; private set; }

        public User(string username, string passwordHash, UserRole role = UserRole.Receptionist)
        {
            SetUsername(username);
            SetPasswordHash(passwordHash);
            SetRole(role);
        }

        internal User(int id, string username, string passwordHash, UserRole role)
            : this(username, passwordHash, role)
        {
            Id = id;
        }

        public void UpdateCredentials(string username, string passwordHash)
        {
            SetUsername(username);
            SetPasswordHash(passwordHash);
        }

        public void SetRole(UserRole role)
        {
            if (!Enum.IsDefined(typeof(UserRole), role))
            {
                throw new ArgumentOutOfRangeException(nameof(role));
            }

            Role = role;
        }

        public bool IsAdmin()
        {
            return Role == UserRole.Admin;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Username)
                && !string.IsNullOrWhiteSpace(PasswordHash);
        }

        private void SetUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Ім'я користувача не може бути порожнім.", nameof(username));
            }

            Username = username.Trim();
        }

        private void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentException("Пароль не може бути порожнім.", nameof(passwordHash));
            }

            PasswordHash = passwordHash;
        }

        public override string ToString()
        {
            return $"{Username} ({Role})";
        }
    }
}
