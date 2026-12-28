namespace ATMSimulator.Models
{
    public class Account
    {
        public string AccountNumber { get; set; }
        public string HolderName { get; set; }
        public string PIN { get; set; }
        public decimal Balance { get; set; }

        public Account(string accountNumber, string holderName, string pin, decimal balance)
        {
            AccountNumber = accountNumber;
            HolderName = holderName;
            PIN = pin;
            Balance = balance;
        }

        // FIX: Added 'virtual' so CurrentAccount can override it
        public virtual bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                return false;

            if (Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }

        // FIX: Changed from void to bool to fix conversion error in image_93466f
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
                return false;

            Balance += amount;
            return true;
        }
    }
}