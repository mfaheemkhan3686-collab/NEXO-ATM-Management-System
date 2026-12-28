using System;

namespace ATMSimulator.Models
{
    public abstract class ATMOperation
    {
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string AccountNumber { get; set; }

        protected ATMOperation(decimal amount, DateTime date, string accountNumber)
        {
            Amount = amount;
            Date = date;
            AccountNumber = accountNumber;
        }

        public abstract bool Process();

        public virtual string DisplayDetails()
        {
            return $"Date: {Date:yyyy-MM-dd HH:mm:ss}\nAccount: {AccountNumber}\nAmount: ${Amount:F2}";
        }
    }
}
