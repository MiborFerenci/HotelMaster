using System;
using System.Text.RegularExpressions;

namespace HotelMaster.Models
{
    public class Guest
    {
        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public int Id { get; internal set; }
        public string FullName { get; private set; }
        public string PassportData { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }

        public Guest(string fullName, string phone, string email = null, string passportData = null)
        {
            SetFullName(fullName);
            SetPhone(phone);
            SetEmail(email);
            PassportData = NormalizeOptional(passportData);
        }

        internal Guest(int id, string fullName, string passportData, string phone, string email)
            : this(fullName, phone, email, passportData)
        {
            Id = id;
        }

        public void UpdateDetails(string fullName, string phone, string email = null, string passportData = null)
        {
            SetFullName(fullName);
            SetPhone(phone);
            SetEmail(email);
            PassportData = NormalizeOptional(passportData);
        }

        public bool IsValid()
        {
            bool emailValid = string.IsNullOrWhiteSpace(Email) || EmailPattern.IsMatch(Email);
            return !string.IsNullOrWhiteSpace(FullName)
                && !string.IsNullOrWhiteSpace(Phone)
                && emailValid;
        }

        private void SetFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException("ПІБ не може бути порожнім.", nameof(fullName));
            }

            FullName = fullName.Trim();
        }

        private void SetPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Телефон не може бути порожнім.", nameof(phone));
            }

            Phone = phone.Trim();
        }

        private void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                Email = null;
                return;
            }

            if (!EmailPattern.IsMatch(email))
            {
                throw new ArgumentException("Некоректна адреса електронної пошти.", nameof(email));
            }

            Email = email.Trim();
        }

        private static string NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(Email) ? FullName : $"{FullName} ({Email})";
        }
    }
}
