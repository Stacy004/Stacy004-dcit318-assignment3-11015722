using System;
using System.Collections.Generic;

namespace FinanceManagementSystem
{

    public record Transaction(
        int Id,
        DateTime Date,
        decimal Amount,
        string Category
    );


    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }


    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[BankTransfer] Processing {transaction.Category} of {transaction.Amount:C} on {transaction.Date:d} via bank transfer.");
        }
    }

    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[MobileMoney] Processing {transaction.Category} of {transaction.Amount:C} on {transaction.Date:d} via mobile money.");
        }
    }

    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[CryptoWallet] Processing {transaction.Category} of {transaction.Amount:C} on {transaction.Date:d} from crypto wallet.");
        }
    }


    public class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number must not be empty.", nameof(accountNumber));

            if (initialBalance < 0)
                throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");

            AccountNumber = accountNumber;
            Balance = initialBalance;
        }


        public virtual void ApplyTransaction(Transaction transaction)
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"[Account] {transaction.Category}: -{transaction.Amount:C}. New Balance: {Balance:C}");
        }
    }


    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance)
            : base(accountNumber, initialBalance)
        {
        }

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
                return;
            }

            Balance -= transaction.Amount;
            Console.WriteLine($"[SavingsAccount] {transaction.Category}: -{transaction.Amount:C}. Updated Balance: {Balance:C}");
        }
    }


    public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {

            var account = new SavingsAccount(accountNumber: "SA-001", initialBalance: 1000m);
            Console.WriteLine($"Account {account.AccountNumber} created with starting balance {account.Balance:C}\n");


            var t1 = new Transaction(Id: 1, Date: DateTime.Now, Amount: 120.50m, Category: "Groceries");
            var t2 = new Transaction(Id: 2, Date: DateTime.Now, Amount: 300m, Category: "Utilities");
            var t3 = new Transaction(Id: 3, Date: DateTime.Now, Amount: 250m, Category: "Entertainment");


            ITransactionProcessor p1 = new MobileMoneyProcessor();
            ITransactionProcessor p2 = new BankTransferProcessor();
            ITransactionProcessor p3 = new CryptoWalletProcessor();

            p1.Process(t1);
            p2.Process(t2);
            p3.Process(t3);
            Console.WriteLine();


            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);
            Console.WriteLine();


            _transactions.AddRange(new[] { t1, t2, t3 });


            Console.WriteLine("Transaction Summary:");
            foreach (var tx in _transactions)
            {
                Console.WriteLine($"  #{tx.Id}: {tx.Category} | {tx.Amount:C} | {tx.Date:g}");
            }
        }
    }

    public static class Program
    {
        public static void Main()
        {
            var app = new FinanceApp();
            app.Run();
        }
    }
}
