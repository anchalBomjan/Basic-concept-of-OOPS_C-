using Encapsulation.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.UI
{

    public class ConsoleUI
    {
        private readonly IBankService _bankService;
        private bool _isRunning = true;

        public ConsoleUI(IBankService bankService)
        {
            _bankService = bankService;
        }

        public void Run()
        {
            while (_isRunning)
            {
                DisplayMainMenu();
                var choice = GetUserChoice();
                ProcessChoice(choice);
            }
        }

        private void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=== BANK MANAGEMENT SYSTEM ===");
            Console.WriteLine("1. Register New Customer");
            Console.WriteLine("2. Open New Account");
            Console.WriteLine("3. Deposit Money");
            Console.WriteLine("4. Withdraw Money");
            Console.WriteLine("5. Transfer Funds");
            Console.WriteLine("6. View Account Statement");
            Console.WriteLine("7. View All Customers");
            Console.WriteLine("8. View All Accounts");
            Console.WriteLine("9. Apply Interest");
            Console.WriteLine("10. Set Overdraft Limit");
            Console.WriteLine("11. Generate Bank Report");
            Console.WriteLine("0. Exit");
            Console.Write("\nEnter your choice: ");
        }

        private int GetUserChoice()
        {
            if (int.TryParse(Console.ReadLine(), out int choice))
                return choice;
            return -1;
        }

        private void ProcessChoice(int choice)
        {
            switch (choice)
            {
                case 1: RegisterCustomer(); break;
                case 2: OpenAccount(); break;
                case 3: Deposit(); break;
                case 4: Withdraw(); break;
                case 5: Transfer(); break;
                case 6: ViewStatement(); break;
                case 7: ViewAllCustomers(); break;
                case 8: ViewAllAccounts(); break;
                case 9: ApplyInterest(); break;
                case 10: SetOverdraftLimit(); break;
                case 11: GenerateReport(); break;
                case 0: Exit(); break;
                default: ShowError("Invalid choice!"); break;
            }

            if (choice != 0)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private void RegisterCustomer()
        {
            try
            {
                Console.WriteLine("\n=== REGISTER CUSTOMER ===");

                Console.Write("Full Name: ");
                string name = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Phone: ");
                string phone = Console.ReadLine();

                Console.Write("Date of Birth (YYYY-MM-DD): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime dob))
                {
                    ShowError("Invalid date format!");
                    return;
                }

                var customer = _bankService.RegisterCustomer(name, email, phone, dob);
                ShowSuccess($"Customer registered successfully!\nCustomer ID: {customer.Id}");
            }
            catch (Exception ex)
            {
                ShowError($"Registration failed: {ex.Message}");
            }
        }

        private void OpenAccount()
        {
            try
            {
                Console.WriteLine("\n=== OPEN ACCOUNT ===");

                Console.Write("Customer ID: ");
                string customerId = Console.ReadLine();

                Console.Write("Initial Deposit: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal deposit) || deposit < 100)
                {
                    ShowError("Minimum deposit is $100");
                    return;
                }

                var account = _bankService.OpenAccount(customerId, deposit);
                ShowSuccess($"Account opened successfully!\nAccount Number: {account.AccountNumber}\nBalance: {account.Balance:C}");
            }
            catch (Exception ex)
            {
                ShowError($"Failed to open account: {ex.Message}");
            }
        }

        private void Deposit()
        {
            try
            {
                Console.WriteLine("\n=== DEPOSIT MONEY ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Amount: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
                {
                    ShowError("Amount must be positive");
                    return;
                }

                _bankService.Deposit(accountNumber, amount);
                ShowSuccess($"Deposited {amount:C} successfully!");
            }
            catch (Exception ex)
            {
                ShowError($"Deposit failed: {ex.Message}");
            }
        }

        private void Withdraw()
        {
            try
            {
                Console.WriteLine("\n=== WITHDRAW MONEY ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Amount: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
                {
                    ShowError("Amount must be positive");
                    return;
                }

                if (_bankService.Withdraw(accountNumber, amount))
                {
                    ShowSuccess($"Withdrawn {amount:C} successfully!");
                }
                else
                {
                    ShowError("Withdrawal failed: Insufficient funds");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Withdrawal failed: {ex.Message}");
            }
        }

        private void Transfer()
        {
            try
            {
                Console.WriteLine("\n=== TRANSFER FUNDS ===");

                Console.Write("From Account: ");
                string fromAccount = Console.ReadLine();

                Console.Write("To Account: ");
                string toAccount = Console.ReadLine();

                Console.Write("Amount: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
                {
                    ShowError("Amount must be positive");
                    return;
                }

                if (_bankService.Transfer(fromAccount, toAccount, amount))
                {
                    ShowSuccess($"Transferred {amount:C} successfully!");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Transfer failed: {ex.Message}");
            }
        }

        private void ViewStatement()
        {
            try
            {
                Console.WriteLine("\n=== ACCOUNT STATEMENT ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                string statement = _bankService.GetAccountStatement(accountNumber);
                Console.WriteLine("\n" + statement);
            }
            catch (Exception ex)
            {
                ShowError($"Failed to get statement: {ex.Message}");
            }
        }

        private void ViewAllCustomers()
        {
            var customers = _bankService.GetAllCustomers();

            Console.WriteLine("\n=== ALL CUSTOMERS ===");
            Console.WriteLine($"Total: {customers.Count()}\n");

            foreach (var customer in customers)
            {
                Console.WriteLine(customer);
                Console.WriteLine();
            }
        }

        private void ViewAllAccounts()
        {
            var accounts = _bankService.GetAllAccounts();

            Console.WriteLine("\n=== ALL ACCOUNTS ===");
            Console.WriteLine($"Total: {accounts.Count()}\n");

            foreach (var account in accounts)
            {
                Console.WriteLine($"Account: {account.AccountNumber}");
                Console.WriteLine($"Holder: {account.AccountHolderId}");
                Console.WriteLine($"Balance: {account.Balance:C}");
                Console.WriteLine($"Status: {account.Status}");
                Console.WriteLine();
            }
        }

        private void ApplyInterest()
        {
            try
            {
                Console.WriteLine("\n=== APPLY INTEREST ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Interest Rate (%): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal rate) || rate <= 0)
                {
                    ShowError("Invalid interest rate");
                    return;
                }

                _bankService.ApplyInterest(accountNumber, rate);
                ShowSuccess($"Interest of {rate}% applied successfully!");
            }
            catch (Exception ex)
            {
                ShowError($"Failed to apply interest: {ex.Message}");
            }
        }

        private void SetOverdraftLimit()
        {
            try
            {
                Console.WriteLine("\n=== SET OVERDRAFT LIMIT ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Overdraft Limit: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal limit) || limit < 0)
                {
                    ShowError("Invalid limit amount");
                    return;
                }

                _bankService.SetOverdraftLimit(accountNumber, limit);
                ShowSuccess($"Overdraft limit set to {limit:C} successfully!");
            }
            catch (Exception ex)
            {
                ShowError($"Failed to set overdraft limit: {ex.Message}");
            }
        }

        private void GenerateReport()
        {
            // This would use Bank's GenerateReport method
            Console.WriteLine("\n=== BANK REPORT ===");
            Console.WriteLine("Feature coming soon...");
        }

        private void Exit()
        {
            Console.WriteLine("\nSaving data...");
            _bankService.SaveData();
            Console.WriteLine("Thank you for using Bank Management System!");
            _isRunning = false;
        }

        private void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ {message}");
            Console.ResetColor();
        }

        private void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n✗ {message}");
            Console.ResetColor();
        }
    }
}
