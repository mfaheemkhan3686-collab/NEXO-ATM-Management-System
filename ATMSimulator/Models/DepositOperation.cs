using System;

namespace ATMSimulator.Models
{
    public class DepositOperation : ATMOperation
    {
        private Account account;

        public DepositOperation(Account account, decimal amount, DateTime date)
            : base(amount, date, account.AccountNumber)
        {
            this.account = account;
        }

        public override bool Process()
        {
            return account.Deposit(Amount);
        }

        public override string DisplayDetails()
        {
            return $"DEPOSIT\n{base.DisplayDetails()}";
        }
    }
}
