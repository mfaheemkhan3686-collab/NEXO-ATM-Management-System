using System;
using ATMSimulator.Interfaces;

namespace ATMSimulator.Models
{
    public class DepositTransaction : ITransaction
    {
        private Account account;
        private decimal amount;

        public DepositTransaction(Account account, decimal amount)
        {
            this.account = account;
            this.amount = amount;
        }

        public bool ExecuteTransaction()
        {
            return account.Deposit(amount);
        }
    }
}
