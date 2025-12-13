using Encapsulation.Data;
using Encapsulation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.Services
{


    public class BankService : IBankService
    {
        private readonly Bank _bank;
        private readonly IDataStore _dataStore;
        private IDataStore dataStore;

        public BankService(IDataStore dataStore)
        {
            _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
            _bank = new Bank("Console Bank", "CONS");
            LoadData();
        }

        public BankService(IDataStore dataStore)
        {
            this.dataStore = dataStore;
        }

        public Customer RegisterCustomer(string name, string email, string phone, DateTime dob)
        {
            // Generate customer ID
            string customerId = $"CUST{DateTime.Now:yyyyMMddHHmmss}";

            var customer = new Customer(customerId, name, email, phone, dob);
            _bank.RegisterCustomer(customer);

            SaveData();
            return customer;
        }

        public Customer GetCustomer(string customerId)
        {
            return _bank.GetCustomer(customerId);
        }

        public BankAccount OpenAccount(string customerId, decimal initialDeposit)
        {
            var customer = _bank.GetCustomer(customerId);
            var account = _bank.OpenAccount(customer, initialDeposit);

            SaveData();
            return account;
        }

        public BankAccount GetAccount(string accountNumber)
        {
            return _bank.GetAccount(accountNumber);
        }

        public void Deposit(string accountNumber, decimal amount)
        {
            var account = _bank.GetAccount(accountNumber);
            account.Deposit(amount);
            SaveData();
        }

        public bool Withdraw(string accountNumber, decimal amount)
        {
            var account = _bank.GetAccount(accountNumber);
            bool success = account.Withdraw(amount);

            if (success) SaveData();
            return success;
        }

        public bool Transfer(string fromAccount, string toAccount, decimal amount)
        {
            if (!_bank.AccountExists(toAccount))
                throw new InvalidOperationException($"Recipient account {toAccount} not found");

            var sourceAccount = _bank.GetAccount(fromAccount);
            var targetAccount = _bank.GetAccount(toAccount);

            sourceAccount.Transfer(targetAccount, amount);
            SaveData();
            return true;
        }

        public IEnumerable<BankAccount> GetAllAccounts()
        {
            return _bank.GetAllAccounts();
        }

        public IEnumerable<Customer> GetAllCustomers()
        {
            return _bank.GetAllCustomers();
        }

        public string GetAccountStatement(string accountNumber)
        {
            var account = _bank.GetAccount(accountNumber);
            return account.GetAccountStatement();
        }

        public void ApplyInterest(string accountNumber, decimal rate)
        {
            var account = _bank.GetAccount(accountNumber);
            account.ApplyInterest(rate);
            SaveData();
        }

        public void SetOverdraftLimit(string accountNumber, decimal limit)
        {
            var account = _bank.GetAccount(accountNumber);
            account.SetOverdraftLimit(limit);
            SaveData();
        }

        public void SaveData()
        {
            var bankData = new BankData
            {
                Name = _bank.Name,
                Code = _bank.Code,
                Customers = _bank.GetAllCustomers().ToList(),
                Accounts = _bank.GetAllAccounts().ToList()
            };

            _dataStore.Save(bankData);
        }

        public void LoadData()
        {
            try
            {
                var bankData = _dataStore.Load();
                if (bankData != null)
                {
                    // Reconstruct bank from saved data
                    // Implementation details omitted for brevity
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not load data: {ex.Message}");
            }
        }
    }

    public class BankData
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public List<Customer> Customers { get; set; }
        public List<BankAccount> Accounts { get; set; }
    }
}
