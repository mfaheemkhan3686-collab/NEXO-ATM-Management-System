using System;
using System.Data;
using System.Data.SQLite;
using ATMSimulator.Models;

namespace ATMSimulator.Data
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=ATM_Simulator.db;Version=3;";

        public void InitializeDatabase()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Accounts (
                                AccountNumber TEXT PRIMARY KEY, 
                                HolderName TEXT, 
                                PIN TEXT, 
                                Balance DECIMAL,
                                SecretAnimal TEXT);
                               CREATE TABLE IF NOT EXISTS Transactions (
                                TransactionID INTEGER PRIMARY KEY AUTOINCREMENT, 
                                AccountNumber TEXT, TransactionType TEXT, Amount DECIMAL, TransactionDate TEXT);";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn)) { cmd.ExecuteNonQuery(); }
            }
        }

        // --- ADMIN METHODS ---
        // Fix for image_69c205: Added DeleteAccount
        public bool DeleteAccount(string accNo)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Accounts WHERE AccountNumber = @acc";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@acc", accNo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllAccounts()
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT AccountNumber, HolderName, Balance, SecretAnimal FROM Accounts";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn)) { da.Fill(dt); }
            }
            return dt;
        }

        // --- TRANSACTION METHODS ---
        // Fix for image_69c568: Added TransferFunds
        public bool TransferFunds(string senderAcc, string receiverAcc, decimal amount)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        UpdateBalanceInside(senderAcc, -amount, conn, trans);
                        UpdateBalanceInside(receiverAcc, amount, conn, trans);
                        AddTransactionInside(senderAcc, $"Transfer to {receiverAcc}", -amount, conn, trans);
                        AddTransactionInside(receiverAcc, $"Transfer from {senderAcc}", amount, conn, trans);
                        trans.Commit(); return true;
                    }
                    catch { trans.Rollback(); return false; }
                }
            }
        }

        // Fix for image_69c568: Added GetTransactionHistory
        public DataTable GetTransactionHistory(string accNo)
        {
            DataTable dt = new DataTable();
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TransactionType, Amount, TransactionDate FROM Transactions WHERE AccountNumber=@acc ORDER BY TransactionDate DESC";
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@acc", accNo);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public bool UpdateBalance(string accNo, decimal newBalance)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("UPDATE Accounts SET Balance = @bal WHERE AccountNumber = @acc", conn))
                {
                    cmd.Parameters.AddWithValue("@bal", newBalance);
                    cmd.Parameters.AddWithValue("@acc", accNo);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public void AddTransaction(string accNo, string type, decimal amt)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                AddTransactionInside(accNo, type, amt, conn, null);
            }
        }

        // --- PRIVATE HELPERS ---
        private void UpdateBalanceInside(string accNo, decimal change, SQLiteConnection conn, SQLiteTransaction trans)
        {
            string query = "UPDATE Accounts SET Balance = Balance + @change WHERE AccountNumber = @acc";
            using (SQLiteCommand cmd = new SQLiteCommand(query, conn, trans))
            {
                cmd.Parameters.AddWithValue("@change", change);
                cmd.Parameters.AddWithValue("@acc", accNo);
                cmd.ExecuteNonQuery();
            }
        }

        private void AddTransactionInside(string accNo, string type, decimal amt, SQLiteConnection conn, SQLiteTransaction trans)
        {
            string query = "INSERT INTO Transactions (AccountNumber, TransactionType, Amount, TransactionDate) VALUES (@acc, @type, @amt, @date)";
            using (SQLiteCommand cmd = new SQLiteCommand(query, conn, trans))
            {
                cmd.Parameters.AddWithValue("@acc", accNo);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@amt", amt);
                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        // --- ACCOUNT AUTHENTICATION ---
        public bool CreateAccount(string accNo, string name, string pin, string type, decimal balance, string animal)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                // A duplicate AccountNumber returns zero affected rows; other SQLite errors still propagate.
                string query = "INSERT INTO Accounts (AccountNumber, HolderName, PIN, Balance, SecretAnimal) VALUES (@acc, @name, @pin, @bal, @animal) ON CONFLICT(AccountNumber) DO NOTHING";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@acc", accNo);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@pin", pin);
                    cmd.Parameters.AddWithValue("@bal", balance);
                    cmd.Parameters.AddWithValue("@animal", animal.ToLower());
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public Account GetAccount(string accountNumber, string pin)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Accounts WHERE AccountNumber = @acc AND PIN = @pin";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@acc", accountNumber);
                    cmd.Parameters.AddWithValue("@pin", pin);
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            return new Account(r["AccountNumber"].ToString(), r["HolderName"].ToString(),
                                               r["PIN"].ToString(), Convert.ToDecimal(r["Balance"]));
                        }
                    }
                }
            }
            return null;
        }

        public bool VerifyAndResetPIN(string accNo, string name, string animal, string newPin)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Accounts WHERE AccountNumber=@acc AND HolderName=@name AND SecretAnimal=@animal";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@acc", accNo);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@animal", animal.ToLower());
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        using (SQLiteCommand up = new SQLiteCommand("UPDATE Accounts SET PIN=@pin WHERE AccountNumber=@acc", conn))
                        {
                            up.Parameters.AddWithValue("@pin", newPin);
                            up.Parameters.AddWithValue("@acc", accNo);
                            return up.ExecuteNonQuery() > 0;
                        }
                    }
                }
            }
            return false;
        }
    }
}