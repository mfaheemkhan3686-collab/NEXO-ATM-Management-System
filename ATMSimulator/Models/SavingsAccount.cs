using System;

namespace ATMSimulator.Models
{
    public class SavingsAccount : Account
    {
        public decimal MinimumBalance { get; set; }

        public SavingsAccount(string accountNumber, string holderName, string pin, decimal initialBalance = 0, decimal minimumBalance = 500)
            : base(accountNumber, holderName, pin, initialBalance)
        {
            MinimumBalance = minimumBalance;
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                return false;

            if (Balance - amount < MinimumBalance)
                return false;

            Balance -= amount;
            return true;
        }
    }
}
