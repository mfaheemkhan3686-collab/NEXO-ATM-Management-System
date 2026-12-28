using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Data;
using ATMSimulator.Models;

namespace ATMSimulator.Forms
{
    public class WithdrawForm : Form
    {
        private Account account;
        private DatabaseHelper db;
        private TextBox txtAmount;
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);

        public WithdrawForm(Account acc, DatabaseHelper dbHelper)
        {
            this.account = acc;
            this.db = dbHelper;
            this.Size = new Size(500, 480);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PrimaryDark;
            this.StartPosition = FormStartPosition.CenterParent;

            this.Paint += WithdrawForm_Paint;

            Label lblTitle = new Label
            {
                Text = "WITHDRAW CASH",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 20),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtAmount = new TextBox
            {
                Location = new Point(100, 80),
                Size = new Size(300, 50),
                Font = new Font("Segoe UI", 24),
                BackColor = Color.FromArgb(47, 53, 66),
                ForeColor = Color.White,
                TextAlign = HorizontalAlignment.Center,
                BorderStyle = BorderStyle.FixedSingle
            };

            int[] amounts = { 20, 50, 100, 200, 500 };
            for (int i = 0; i < amounts.Length; i++)
            {
                Button b = new Button
                {
                    Text = $"${amounts[i]}",
                    Size = new Size(140, 50),
                    Location = new Point(i % 2 == 0 ? 100 : 260, 150 + (i / 2 * 60)),
                    BackColor = Color.FromArgb(72, 84, 96),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                int val = amounts[i];
                b.Click += (s, e) => txtAmount.Text = val.ToString();
                this.Controls.Add(b);
            }

            Button btnConfirm = new Button
            {
                Text = "CONFIRM WITHDRAWAL",
                Size = new Size(300, 60),
                Location = new Point(100, 340),
                BackColor = AccentGreen,
                ForeColor = PrimaryDark,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            Button btnBack = new Button
            {
                Text = "BACK TO MENU",
                Size = new Size(300, 30),
                Location = new Point(100, 410),
                ForeColor = Color.Gray,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, txtAmount, btnConfirm, btnBack });
        }

        private void WithdrawForm_Paint(object sender, PaintEventArgs e)
        {
            // Fixed Border Logic: No gaps
            int thickness = 3;
            int halfThickness = thickness / 2;
            using (Pen pen = new Pen(AccentGreen, thickness))
            {
                // Draw the rectangle slightly inside the client area to prevent clipping and gaps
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
                if (amount > account.Balance)
                {
                    MessageBox.Show("Insufficient funds in your account.", "NEXO Security", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    decimal newTotal = account.Balance - amount;
                    if (db.UpdateBalance(account.AccountNumber, newTotal))
                    {
                        db.AddTransaction(account.AccountNumber, "Withdrawal", amount);
                        account.Balance = newTotal;
                        using (var receipt = new ReceiptForm("Withdrawal", account.AccountNumber, amount, newTotal))
                        {
                            receipt.ShowDialog();
                        }
                        this.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric amount.", "Input Error");
            }
        }
    }
}