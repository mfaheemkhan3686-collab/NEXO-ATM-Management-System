using System;
using ATMSimulator.Interfaces;

namespace ATMSimulator.Models
{
    public class WithdrawTransaction : ITransaction
    {
        private Account account;
        private decimal amount;

        public WithdrawTransaction(Account account, decimal amount)
        {
            this.account = account;
            this.amount = amount;
        }

        public bool ExecuteTransaction()
        {
            return account.Withdraw(amount);
        }
    }
}
