using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.Models
{

    public class Customer
    {
        private string _id;
        private string _name;
        private string _email;
        private string _phone;
        private DateTime _dateOfBirth;
        private List<string> _accountNumbers;

        public string Id
        {
            get => _id;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Customer ID is required");
                _id = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 2)
                    throw new ArgumentException("Name must be at least 2 characters");
                _name = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (!IsValidEmail(value))
                    throw new ArgumentException("Invalid email format");
                _email = value;
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (!IsValidPhone(value))
                    throw new ArgumentException("Invalid phone number");
                _phone = value;
            }
        }

        public int Age => CalculateAge();
        public IReadOnlyList<string> AccountNumbers => _accountNumbers.AsReadOnly();

        public Customer(string id, string name, string email, string phone, DateTime dateOfBirth)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;

            if (dateOfBirth > DateTime.Now.AddYears(-18))
                throw new ArgumentException("Customer must be at least 18 years old");

            _dateOfBirth = dateOfBirth;
            _accountNumbers = new List<string>();
        }

        public void AddAccount(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number is required");

            if (_accountNumbers.Contains(accountNumber))
                throw new InvalidOperationException("Account already exists for this customer");

            _accountNumbers.Add(accountNumber);
        }

        public void RemoveAccount(string accountNumber)
        {
            _accountNumbers.Remove(accountNumber);
        }

        private int CalculateAge()
        {
            var today = DateTime.Today;
            var age = today.Year - _dateOfBirth.Year;

            if (_dateOfBirth.Date > today.AddYears(-age))
                age--;

            return age;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            // Simple validation - real project would use regex
            return !string.IsNullOrWhiteSpace(phone) && phone.Length >= 10;
        }

        public override string ToString()
        {
            return $"{Name} (ID: {Id}) - {Email} - {Phone} - Age: {Age}";
        }
    }
}
