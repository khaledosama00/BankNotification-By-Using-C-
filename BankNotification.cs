
using System;
namespace BankNotification
{
    public delegate void BalanceLowHendler(decimal balance);
    class BankAccount
    {
        public event BalanceLowHendler BalanceLow;
        public decimal Balance { get; private set;}
        public BankAccount (decimal initialBalance)
        {
            Balance = initialBalance;
        }
        public void withdraw(decimal amount)
        {
            Balance -= amount;
            Console.WriteLine($"withdraw {amount}, Current Balance = {Balance}");
            if (Balance < 100) onBalanceLow(Balance);
            
        }
        protected virtual void onBalanceLow(decimal balance)
        {
            BalanceLow?.Invoke(balance);
        }
    }
    class Program
    {
        static void Main()
        {
            BankAccount account = new BankAccount (500);
            account.BalanceLow += balance =>
            {
                Console.WriteLine($"Warning Your balance is low: {balance} EGP");

            };
            account.withdraw(200);
            account.withdraw(150);
            account.withdraw(180);

            Console.ReadKey();

        }
    }
}

