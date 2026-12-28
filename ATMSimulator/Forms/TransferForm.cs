using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Data;
using ATMSimulator.Models;

namespace ATMSimulator.Forms
{
    public partial class TransferForm : Form
    {
        private Account sender;
        private DatabaseHelper db;
        private TextBox txtTargetAcc, txtAmount;
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);

        public TransferForm(Account sender, DatabaseHelper db)
        {
            this.sender = sender;
            this.db = db;
            this.Size = new Size(500, 450);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PrimaryDark;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Paint += (s, e) => DrawSeamlessBorder(e.Graphics);

            Label lblTitle = new Label
            {
                Text = "INTERNAL TRANSFER",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 30),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Input Fields
            AddInputLabel("DESTINATION ACCOUNT NUMBER", 100);
            txtTargetAcc = CreateStyledTextBox(130);

            AddInputLabel("AMOUNT TO TRANSFER", 200);
            txtAmount = CreateStyledTextBox(230);

            Button btnConfirm = new Button
            {
                Text = "AUTHORIZE TRANSFER",
                Size = new Size(300, 50),
                Location = new Point(100, 310),
                BackColor = AccentGreen,
                ForeColor = PrimaryDark,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.Click += BtnConfirm_Click;

            Button btnCancel = new Button
            {
                Text = "CANCEL",
                Size = new Size(300, 30),
                Location = new Point(100, 370),
                ForeColor = Color.Gray,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, txtTargetAcc, txtAmount, btnConfirm, btnCancel });
        }

        private void AddInputLabel(string text, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = AccentGreen,
                Location = new Point(100, y),
                Size = new Size(300, 20)
            });
        }

        private TextBox CreateStyledTextBox(int y)
        {
            return new TextBox
            {
                Location = new Point(100, y),
                Size = new Size(300, 40),
                Font = new Font("Segoe UI", 14),
                BackColor = Color.FromArgb(47, 53, 66),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center
            };
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            string targetAccNo = txtTargetAcc.Text.Trim();

            // 1. Validations
            if (string.IsNullOrEmpty(targetAccNo))
            {
                MessageBox.Show("Please enter a destination account number.", "NEXO Validation");
                return;
            }

            if (targetAccNo == this.sender.AccountNumber)
            {
                MessageBox.Show("You cannot transfer money to yourself.", "NEXO Validation");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "NEXO Validation");
                return;
            }

            if (amount > this.sender.Balance)
            {
                MessageBox.Show("Insufficient funds for this transfer.", "NEXO Security");
                return;
            }

            // 2. Execute Database Transfer
            if (db.TransferFunds(this.sender.AccountNumber, targetAccNo, amount))
            {
                // Update local balance
                this.sender.Balance -= amount;

                // 3. Popup the Receipt immediately
                using (var receipt = new ReceiptForm("Internal Transfer", this.sender.AccountNumber, amount, this.sender.Balance))
                {
                    receipt.ShowDialog();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Transfer Failed. Please verify the destination account exists.", "NEXO Error");
            }
        }

        private void DrawSeamlessBorder(Graphics g)
        {
            int t = 3;
            using (Pen p = new Pen(AccentGreen, t))
            {
                g.DrawRectangle(p, new Rectangle(t / 2, t / 2, this.ClientSize.Width - t, this.ClientSize.Height - t));
            }
        }
    }
}