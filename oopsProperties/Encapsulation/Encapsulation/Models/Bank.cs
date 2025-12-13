using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.Models
{

    public class Bank
    {
        private string _name;
        private string _code;
        private Dictionary<string, BankAccount> _accounts;
        private Dictionary<string, Customer> _customers;

        public string Name
        {
            get => _name;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Bank name is required");
                _name = value;
            }
        }

        public string Code
        {
            get => _code;
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length != 4)
                    throw new ArgumentException("Bank code must be 4 characters");
                _code = value.ToUpper();
            }
        }

        public decimal TotalDeposits => _accounts.Values.Sum(a => a.Balance > 0 ? a.Balance : 0);
        public decimal TotalAssets => _accounts.Values.Sum(a => a.Balance);
        public int CustomerCount => _customers.Count;
        public int AccountCount => _accounts.Count;

        public Bank(string name, string code)
        {
            Name = name;
            Code = code;
            _accounts = new Dictionary<string, BankAccount>();
            _customers = new Dictionary<string, Customer>();
        }

        public BankAccount OpenAccount(Customer customer, decimal initialDeposit)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (!_customers.ContainsKey(customer.Id))
                throw new InvalidOperationException("Customer not registered with bank");

            var account = new BankAccount(customer.Id, initialDeposit);

            _accounts[account.AccountNumber] = account;
            customer.AddAccount(account.AccountNumber);

            return account;
        }

        public void RegisterCustomer(Customer customer)
        {
            if (_customers.ContainsKey(customer.Id))
                throw new InvalidOperationException($"Customer {customer.Id} already exists");

            _customers[customer.Id] = customer;
        }

        public Customer GetCustomer(string customerId)
        {
            if (!_customers.ContainsKey(customerId))
                throw new KeyNotFoundException($"Customer {customerId} not found");

            return _customers[customerId];
        }

        public BankAccount GetAccount(string accountNumber)
        {
            if (!_accounts.ContainsKey(accountNumber))
                throw new KeyNotFoundException($"Account {accountNumber} not found");

            return _accounts[accountNumber];
        }

        public bool AccountExists(string accountNumber)
        {
            return _accounts.ContainsKey(accountNumber);
        }

        public bool CustomerExists(string customerId)
        {
            return _customers.ContainsKey(customerId);
        }

        public IEnumerable<BankAccount> GetAllAccounts()
        {
            return _accounts.Values;
        }

        public IEnumerable<Customer> GetAllCustomers()
        {
            return _customers.Values;
        }

        public IEnumerable<BankAccount> GetCustomerAccounts(string customerId)
        {
            var customer = GetCustomer(customerId);
            return customer.AccountNumbers
                .Select(accNum => GetAccount(accNum));
        }

        public void CloseAccount(string accountNumber)
        {
            var account = GetAccount(accountNumber);
            account.CloseAccount();

            // Remove from customer's account list
            var customer = GetCustomer(account.AccountHolderId);
            customer.RemoveAccount(accountNumber);
        }

        public void GenerateReport()
        {
            Console.WriteLine($"\n=== BANK REPORT: {Name} ({Code}) ===");
            Console.WriteLine($"Total Customers: {CustomerCount}");
            Console.WriteLine($"Total Accounts: {AccountCount}");
            Console.WriteLine($"Total Deposits: {TotalDeposits:C}");
            Console.WriteLine($"Total Assets: {TotalAssets:C}");
            Console.WriteLine($"Average Balance: {(AccountCount > 0 ? TotalAssets / AccountCount : 0):C}");

            // Top 5 accounts by balance
            var topAccounts = _accounts.Values
                .OrderByDescending(a => a.Balance)
                .Take(5);

            Console.WriteLine("\nTop 5 Accounts:");
            foreach (var account in topAccounts)
            {
                Console.WriteLine($"  {account.AccountNumber}: {account.Balance:C}");
            }
        }
    }

}
