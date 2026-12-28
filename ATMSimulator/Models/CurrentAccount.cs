using System;

namespace ATMSimulator.Models
{
    public class CurrentAccount : Account
    {
        public decimal OverdraftLimit { get; set; }

        public CurrentAccount(string accountNumber, string holderName, string pin, decimal initialBalance = 0, decimal overdraftLimit = 1000)
            : base(accountNumber, holderName, pin, initialBalance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                return false;

            if (Balance - amount < -OverdraftLimit)
                return false;

            Balance -= amount;
            return true;
        }
    }
}
