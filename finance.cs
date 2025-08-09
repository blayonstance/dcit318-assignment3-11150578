using System;
using System.Collections.Generic;

namespace FinanceManagementSystem
{
    
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

    
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }

   
    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[MobileMoney] Processed {transaction.Category} for GHC{transaction.Amount} on {transaction.Date.ToShortDateString()}");
        }
    }

    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[BankTransfer] Processed {transaction.Category} for GHC{transaction.Amount} on {transaction.Date.ToShortDateString()}");
        }
    }

    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"[CryptoWallet] Processed {transaction.Category} for GHC{transaction.Amount} on {transaction.Date.ToShortDateString()}");
        }
    }

    
    public class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        public virtual void ApplyTransaction(Transaction transaction)
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"[Account] Applied transaction. New balance: GHC{Balance:0.00}");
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
                Console.WriteLine("[SavingsAccount] Insufficient funds for this transaction.");
            }
            else
            {
                Balance -= transaction.Amount;
                Console.WriteLine($"[SavingsAccount] Transaction applied. Remaining balance: GHC{Balance:0.00}");
            }
        }
    }

    
    public class FinanceApp
    {
        private List<Transaction> _transactions = new();

        public void Run()
        {
            Console.WriteLine("=== Running Finance Management System ===\n");

            
            var account = new SavingsAccount("ACC-1001", 1000);

          
            var transaction1 = new Transaction(1, DateTime.Now, 150, "Groceries");
            var transaction2 = new Transaction(2, DateTime.Now, 300, "Utilities");
            var transaction3 = new Transaction(3, DateTime.Now, 800, "Entertainment");

            
            ITransactionProcessor mobileProcessor = new MobileMoneyProcessor();
            ITransactionProcessor bankProcessor = new BankTransferProcessor();
            ITransactionProcessor cryptoProcessor = new CryptoWalletProcessor();

            mobileProcessor.Process(transaction1);
            bankProcessor.Process(transaction2);
            cryptoProcessor.Process(transaction3);

            Console.WriteLine();

            
            account.ApplyTransaction(transaction1);
            account.ApplyTransaction(transaction2);
            account.ApplyTransaction(transaction3);

            Console.WriteLine();

            
            _transactions.AddRange(new[] { transaction1, transaction2, transaction3 });

            Console.WriteLine("=== All Transactions Stored ===");
            foreach (var tx in _transactions)
            {
                Console.WriteLine($"- [{tx.Id}] {tx.Category}: GHC{tx.Amount} on {tx.Date.ToShortDateString()}");
            }
        }

        public static void Main()
        {
            var app = new FinanceApp();
            app.Run();
        }
    }
}
