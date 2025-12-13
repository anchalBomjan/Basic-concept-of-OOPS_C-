using Encapsulation.Data;
using Encapsulation.Services;
using Encapsulation.UI;

class Program
{
    static void Main()
    {
        Console.Title = "Bank Management System";

        // Initialize components
        IDataStore dataStore = new FileDataStore("bankdata.json");
        IBankService bankService = new BankService(dataStore);
        ConsoleUI ui = new ConsoleUI(bankService);

        // Run application
        ui.Run();
    }
}