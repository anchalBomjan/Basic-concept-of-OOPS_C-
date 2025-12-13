using Encapsulation.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.Services
{
    //─ Services/ (Encapsulated business logic)
    //│   ├── IBankService.cs
    //│   └── BankService.cs


    public interface IBankService
    {
        // Customer operations
        Customer RegisterCustomer(string name, string email, string phone, DateTime dob);
        Customer GetCustomer(string customerId);

        // Account operations
        BankAccount OpenAccount(string customerId, decimal initialDeposit);
        BankAccount GetAccount(string accountNumber);
        void Deposit(string accountNumber, decimal amount);
        bool Withdraw(string accountNumber, decimal amount);
        bool Transfer(string fromAccount, string toAccount, decimal amount);

        // Query operations
        IEnumerable<BankAccount> GetAllAccounts();
        IEnumerable<Customer> GetAllCustomers();
        string GetAccountStatement(string accountNumber);

        // Bank operations
        void ApplyInterest(string accountNumber, decimal rate);
        void SetOverdraftLimit(string accountNumber, decimal limit);

        // Utility
        void SaveData();
        void LoadData();
    }
}
