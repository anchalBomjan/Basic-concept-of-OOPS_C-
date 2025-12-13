using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Encapsulation.Models
{
    public class BankAccount
    {

        // Private fields - data hiding
        private string _accountNumber;
        private decimal _balance;
        private string _accountHolderId;
        private List<Transaction> _transactions;
        private AccountStatus _status;
        private decimal _overdraftLimit;

        // Constants
        private const decimal MIN_BALANCE = 100m;
        private const decimal MAX_WITHDRAWAL = 10000m;

        // Properties with encapsulation
        public string AccountNumber
        {
            get => _accountNumber;
            private set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length != 10)
                    throw new ArgumentException("Account number must be 10 digits");
                _accountNumber = value;
            }
        }

        public decimal Balance
        {
            get => _balance;
            private set
            {
                if (value < -_overdraftLimit)
                    throw new InvalidOperationException("Exceeds overdraft limit");
                _balance = Math.Round(value, 2); // Always round to 2 decimal places
            }
        }

        public string AccountHolderId => _accountHolderId;
        public AccountStatus Status => _status;
        public decimal OverdraftLimit => _overdraftLimit;

        // Read-only collection - returns copy to prevent external modification
        public IReadOnlyList<Transaction> Transactions => _transactions?.AsReadOnly();

        // Constructor with validation
        public BankAccount(string accountHolderId, decimal initialDeposit)
        {
            if (string.IsNullOrWhiteSpace(accountHolderId))
                throw new ArgumentException("Account holder ID is required");

            if (initialDeposit < MIN_BALANCE)
                throw new ArgumentException($"Minimum deposit is {MIN_BALANCE:C}");

            AccountNumber = GenerateAccountNumber();
            _accountHolderId = accountHolderId;
            Balance = initialDeposit;
            _transactions = new List<Transaction>();
            _status = AccountStatus.Active;
            _overdraftLimit = 0;

            AddTransaction("Account opened", initialDeposit);
        }

        // Business methods
        public void Deposit(decimal amount)
        {
            ValidateActiveAccount();

            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive");

            if (amount > 50000)
                throw new ArgumentException("Large deposits require manager approval");

            Balance += amount;
            AddTransaction("Deposit", amount);
        }

        public bool Withdraw(decimal amount, string description = "Withdrawal")
        {
            ValidateActiveAccount();

            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive");

            if (amount > MAX_WITHDRAWAL)
                throw new ArgumentException($"Maximum withdrawal per transaction is {MAX_WITHDRAWAL:C}");

            if (amount > Balance + _overdraftLimit)
                return false; // Insufficient funds

            Balance -= amount;
            AddTransaction(description, -amount);
            return true;
        }

        public void Transfer(BankAccount recipient, decimal amount)
        {
            if (recipient == null)
                throw new ArgumentNullException(nameof(recipient));

            if (recipient._accountNumber == this._accountNumber)
                throw new InvalidOperationException("Cannot transfer to same account");

            ValidateActiveAccount();
            recipient.ValidateActiveAccount();

            if (Withdraw(amount, $"Transfer to {recipient.AccountNumber}"))
            {
                recipient.Deposit(amount);
                recipient.AddTransaction($"Transfer from {this.AccountNumber}", amount);
            }
            else
            {
                throw new InvalidOperationException("Transfer failed due to insufficient funds");
            }
        }

        public void ApplyInterest(decimal rate)
        {
            ValidateActiveAccount();

            if (rate <= 0 || rate > 20)
                throw new ArgumentException("Invalid interest rate");

            decimal interest = Math.Round(Balance * rate / 100, 2);
            Balance += interest;
            AddTransaction("Interest Applied", interest);
        }

        public void SetOverdraftLimit(decimal limit)
        {
            ValidateActiveAccount();

            if (limit < 0 || limit > 1000)
                throw new ArgumentException("Overdraft limit must be between 0 and 1000");

            // Business rule: Need minimum balance for overdraft
            if (limit > 0 && Balance < 500)
                throw new InvalidOperationException("Minimum balance of 500 required for overdraft");

            _overdraftLimit = limit;
            AddTransaction($"Overdraft limit set to {limit:C}", 0);
        }

        public void CloseAccount()
        {
            if (Balance != 0)
                throw new InvalidOperationException("Account balance must be zero to close");

            _status = AccountStatus.Closed;
            AddTransaction("Account closed", 0);
        }

        public void SuspendAccount()
        {
            _status = AccountStatus.Suspended;
            AddTransaction("Account suspended", 0);
        }

        public void ReactivateAccount()
        {
            if (_status != AccountStatus.Suspended)
                throw new InvalidOperationException("Only suspended accounts can be reactivated");

            _status = AccountStatus.Active;
            AddTransaction("Account reactivated", 0);
        }

        public string GetAccountStatement(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var filteredTransactions = _transactions;

            if (fromDate.HasValue)
                filteredTransactions = filteredTransactions.Where(t => t.Timestamp >= fromDate.Value).ToList();

            if (toDate.HasValue)
                filteredTransactions = filteredTransactions.Where(t => t.Timestamp <= toDate.Value).ToList();

            var statement = new System.Text.StringBuilder();
            statement.AppendLine($"Account Statement: {AccountNumber}");
            statement.AppendLine($"Holder: {AccountHolderId}");
            statement.AppendLine($"Period: {fromDate?.ToString("yyyy-MM-dd") ?? "Beginning"} to {toDate?.ToString("yyyy-MM-dd") ?? "Now"}");
            statement.AppendLine(new string('-', 60));

            foreach (var transaction in filteredTransactions.OrderBy(t => t.Timestamp))
            {
                statement.AppendLine($"{transaction.Timestamp:yyyy-MM-dd HH:mm} | {transaction.Description,-30} | {transaction.Amount,10:C} | {transaction.BalanceAfter,10:C}");
            }

            statement.AppendLine(new string('-', 60));
            statement.AppendLine($"Current Balance: {Balance:C}");
            statement.AppendLine($"Available Balance: {Balance + OverdraftLimit:C}");

            return statement.ToString();
        }

        // Private helper methods
        private void ValidateActiveAccount()
        {
            if (_status != AccountStatus.Active)
                throw new InvalidOperationException($"Account is {_status}");
        }

        private void AddTransaction(string description, decimal amount)
        {
            var transaction = new Transaction(
                description,
                amount,
                Balance
            );

            _transactions.Add(transaction);

            // Business rule: Maintain only last 100 transactions
            if (_transactions.Count > 100)
            {
                _transactions.RemoveAt(0);
            }
        }

        private string GenerateAccountNumber()
        {
            // Real implementation would use database sequence
            return $"AC{DateTime.Now:yyyyMMddHHmmssfff}".Substring(0, 10);
        }

        // Static factory method
        public static BankAccount CreateSavingsAccount(string accountHolderId, decimal initialDeposit)
        {
            var account = new BankAccount(accountHolderId, initialDeposit);
            account.ApplyInterest(2.5m); // Initial bonus interest
            return account;
        }
    }

    public enum AccountStatus
    {
        Active,
        Suspended,
        Closed
    }
}

