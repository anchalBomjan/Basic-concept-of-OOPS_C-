using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.Models
{

    //public class Transaction
    //{
    //    // Immutable properties
    //    public DateTime Timestamp { get; }
    //    public string Description { get; }
    //    public decimal Amount { get; }
    //    public decimal BalanceAfter { get; }

    //    // Private constructor
    //    private Transaction(string description, decimal amount, decimal balanceAfter)
    //    {
    //        Timestamp = DateTime.UtcNow;
    //        Description = description ?? throw new ArgumentNullException(nameof(description));
    //        Amount = amount;
    //        BalanceAfter = balanceAfter;
    //    }

    //    // Factory method for controlled creation
    //    public static Transaction Create(string description, decimal amount, decimal balanceAfter)
    //    {
    //        if (string.IsNullOrWhiteSpace(description))
    //            throw new ArgumentException("Description is required");

    //        return new Transaction(description, amount, balanceAfter);
    //    }

    //    // Implicit conversion for BankAccount internal use
    //    public static implicit operator Transaction((string desc, decimal amt, decimal balance) tuple)
    //    {
    //        return Create(tuple.desc, tuple.amt, tuple.balance);
    //    }
    //}

    // Models/Transaction.cs
    using System.Text.Json.Serialization;

    namespace BankConsoleApp.Models
    {
        public class Transaction
        {
            [JsonPropertyName("timestamp")]
            public DateTime Timestamp { get; set; }

            [JsonPropertyName("description")]
            public string Description { get; set; }

            [JsonPropertyName("amount")]
            public decimal Amount { get; set; }

            [JsonPropertyName("balanceAfter")]
            public decimal BalanceAfter { get; set; }

            // PUBLIC CONSTRUCTOR for JSON deserialization
            public Transaction() { }

            // PUBLIC CONSTRUCTOR
            public Transaction(string description, decimal amount, decimal balanceAfter)
            {
                Timestamp = DateTime.UtcNow;
                Description = description;
                Amount = amount;
                BalanceAfter = balanceAfter;
            }
        }
    }
}
