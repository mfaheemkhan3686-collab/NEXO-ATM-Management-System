using System;

namespace ATMSimulator.Models
{
    public class WithdrawOperation : ATMOperation
    {
        private Account account;

        public WithdrawOperation(Account account, decimal amount, DateTime date)
            : base(amount, date, account.AccountNumber)
        {
            this.account = account;
        }

        public override bool Process()
        {
            return account.Withdraw(Amount);
        }

        public override string DisplayDetails()
        {
            return $"WITHDRAWAL\n{base.DisplayDetails()}";
        }
    }
}
