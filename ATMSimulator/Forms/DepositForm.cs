using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Data;
using ATMSimulator.Models;

namespace ATMSimulator.Forms
{
    public class DepositForm : Form
    {
        private Account account;
        private DatabaseHelper db;
        private TextBox txtAmount;
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);

        public DepositForm(Account acc, DatabaseHelper dbHelper)
        {
            this.account = acc;
            this.db = dbHelper;
            this.Size = new Size(500, 400);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PrimaryDark;
            this.StartPosition = FormStartPosition.CenterParent;

            this.Paint += DepositForm_Paint;

            Label lblTitle = new Label
            {
                Text = "DEPOSIT FUNDS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 40),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblInstruction = new Label
            {
                Text = "INSERT BILLS OR ENTER AMOUNT",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(0, 90),
                Size = new Size(500, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtAmount = new TextBox
            {
                Location = new Point(100, 130),
                Size = new Size(300, 50),
                Font = new Font("Segoe UI", 24),
                BackColor = Color.FromArgb(47, 53, 66),
                ForeColor = AccentGreen,
                TextAlign = HorizontalAlignment.Center,
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnConfirm = new Button
            {
                Text = "CONFIRM DEPOSIT",
                Size = new Size(300, 60),
                Location = new Point(100, 220),
                BackColor = AccentGreen,
                ForeColor = PrimaryDark,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            Button btnCancel = new Button
            {
                Text = "CANCEL",
                Size = new Size(300, 40),
                Location = new Point(100, 290),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, lblInstruction, txtAmount, btnConfirm, btnCancel });
        }

        private void DepositForm_Paint(object sender, PaintEventArgs e)
        {
            // Fixed Border Logic: No gaps
            int thickness = 3;
            int halfThickness = thickness / 2;
            using (Pen pen = new Pen(AccentGreen, thickness))
            {
                e.Graphics.DrawRectangle(pen,
                    new Rectangle(halfThickness,
                                  halfThickness,
                                  this.ClientSize.Width - thickness,
                                  this.ClientSize.Height - thickness));
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amount) && amount > 0)
            {
                decimal newTotal = account.Balance + amount;
                if (db.UpdateBalance(account.AccountNumber, newTotal))
                {
                    db.AddTransaction(account.AccountNumber, "Deposit", amount);
                    account.Balance = newTotal;
                    using (var receipt = new ReceiptForm("Deposit", account.AccountNumber, amount, newTotal))
                    {
                        receipt.ShowDialog();
                    }
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid amount to deposit.", "NEXO Security");
            }
        }
    }
}