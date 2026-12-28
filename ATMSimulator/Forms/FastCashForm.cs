using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Models;
using ATMSimulator.Data;

namespace ATMSimulator.Forms
{
    public partial class FastCashForm : Form
    {
        private Account account;
        private DatabaseHelper dbHelper;
        private FlowLayoutPanel buttonGrid;
        private Label lblHeader, lblNexo;

        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);
        private readonly Color CardBack = Color.FromArgb(47, 54, 64);
        private readonly Color LogoutRed = Color.FromArgb(255, 107, 107);

        public FastCashForm(Account acc, DatabaseHelper db)
        {
            this.account = acc;
            this.dbHelper = db;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = PrimaryDark;

            int screenW = Screen.PrimaryScreen.Bounds.Width;
            int screenH = Screen.PrimaryScreen.Bounds.Height;

            Panel centerContainer = new Panel
            {
                Size = new Size(850, 750),
                BackColor = Color.Transparent
            };
            centerContainer.Location = new Point((screenW - centerContainer.Width) / 2, (screenH - centerContainer.Height) / 2);

            lblNexo = new Label
            {
                Text = "NEXO",
                Font = new Font("Segoe UI", 48, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(850, 90),
                Location = new Point(0, 0)
            };

            lblHeader = new Label
            {
                Text = $"WELCOME BACK, {account.AccountNumber}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(850, 30),
                Location = new Point(0, 100)
            };

            buttonGrid = new FlowLayoutPanel
            {
                Size = new Size(850, 500),
                Location = new Point(0, 150),
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(35, 0, 0, 0)
            };

            int[] amounts = { 500, 1000, 1500, 2000, 2500, 3000, 4000, 5000 };
            foreach (int amount in amounts) { AddAmountButton(amount); }

            Button btnBack = new Button
            {
                Text = "BACK TO MENU",
                Size = new Size(770, 60),
                Location = new Point((850 - 770) / 2, 660),
                BackColor = LogoutRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => this.Close();

            centerContainer.Controls.Add(lblNexo);
            centerContainer.Controls.Add(lblHeader);
            centerContainer.Controls.Add(buttonGrid);
            centerContainer.Controls.Add(btnBack);
            this.Controls.Add(centerContainer);
        }

        private void AddAmountButton(int amount)
        {
            Panel p = new Panel { Size = new Size(375, 95), Margin = new Padding(10), BackColor = CardBack, Cursor = Cursors.Hand };

            Label lblTitle = new Label
            {
                Text = $"WITHDRAW ${amount:N0}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = AccentGreen,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Instant Fast Cash Withdrawal",
                Font = new Font("Segoe UI", 9),
                ForeColor = AccentGreen,
                Location = new Point(25, 52),
                AutoSize = true
            };

            // Helper methods to apply hover effect across all sub-controls
            void SetHoverState()
            {
                p.BackColor = AccentGreen;
                lblTitle.ForeColor = PrimaryDark;
                lblSub.ForeColor = PrimaryDark;
            }

            void SetNormalState()
            {
                p.BackColor = CardBack;
                lblTitle.ForeColor = AccentGreen;
                lblSub.ForeColor = AccentGreen;
            }

            // Click Events
            p.Click += (s, e) => ProcessFastCash(amount);
            lblTitle.Click += (s, e) => ProcessFastCash(amount);
            lblSub.Click += (s, e) => ProcessFastCash(amount);

            // Hover Events for Panel
            p.MouseEnter += (s, e) => SetHoverState();
            p.MouseLeave += (s, e) => SetNormalState();

            // Hover Events for Labels (Ensures effect stays active when hovering over text)
            lblTitle.MouseEnter += (s, e) => SetHoverState();
            lblSub.MouseEnter += (s, e) => SetHoverState();

            p.Paint += (s, e) => {
                using (Pen pen = new Pen(AccentGreen, 3))
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, p.Width - 3, p.Height - 3);
                }
            };

            p.Controls.Add(lblTitle);
            p.Controls.Add(lblSub);
            buttonGrid.Controls.Add(p);
        }

        private void ProcessFastCash(int amount)
        {
            if (account.Balance >= (decimal)amount)
            {
                decimal newBalance = account.Balance - (decimal)amount;
                if (dbHelper.UpdateBalance(account.AccountNumber, newBalance))
                {
                    dbHelper.AddTransaction(account.AccountNumber, "Fast Cash", (decimal)amount);
                    account.Balance = newBalance;

                    using (var receipt = new ReceiptForm("Fast Cash", account.AccountNumber, (decimal)amount, account.Balance))
                    {
                        receipt.ShowDialog();
                    }
                    this.Close();
                }
            }
            else { MessageBox.Show("Insufficient funds.", "NEXO Security"); }
        }
    }
}