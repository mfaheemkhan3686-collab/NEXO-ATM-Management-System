using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Models;

namespace ATMSimulator.Forms
{
    public class BalanceForm : Form
    {
        private Label lblTitle, lblAccountNumber, lblHolderName, lblBalanceValue, lblTypeLabel, lblTypeValue, lblLimitLabel, lblLimitValue;
        private Button btnClose;
        private Panel cardPanel, accentLine;
        private Account account;

        // NEXO Theme Colors
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);
        private readonly Color TextLight = Color.FromArgb(210, 218, 226);
        private readonly Color SlateGray = Color.FromArgb(72, 84, 96);

        public BalanceForm(Account account)
        {
            this.account = account;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // 1. Form Setup
            this.Size = new Size(500, 500);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PrimaryDark;
            this.StartPosition = FormStartPosition.CenterParent;

            // Subscribe to the fixed Paint event for the seamless border
            this.Paint += BalanceForm_Paint;

            // 2. Main Card Container (The dark gray box)
            cardPanel = new Panel
            {
                Size = new Size(440, 440),
                Location = new Point(30, 30),
                BackColor = Color.FromArgb(40, 48, 56),
            };

            // Small vertical design accent next to Title
            accentLine = new Panel
            {
                BackColor = AccentGreen,
                Size = new Size(5, 60),
                Location = new Point(0, 20)
            };

            // 3. Header Labels
            lblTitle = new Label
            {
                Text = "BALANCE INQUIRY",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 25),
                Size = new Size(300, 40)
            };

            lblAccountNumber = new Label
            {
                Text = $"ACC: {account.AccountNumber}",
                Font = new Font("Consolas", 10),
                ForeColor = AccentGreen,
                Location = new Point(22, 65),
                Size = new Size(200, 20)
            };

            lblHolderName = new Label
            {
                Text = account.HolderName.ToUpper(),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = TextLight,
                Location = new Point(22, 85),
                Size = new Size(300, 20)
            };

            // Decorative horizontal line
            Panel line = new Panel
            {
                BackColor = SlateGray,
                Size = new Size(390, 1),
                Location = new Point(25, 125)
            };

            // 4. Large Balance Display
            Label lblTotalLabel = new Label
            {
                Text = "TOTAL AVAILABLE BALANCE",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = SlateGray,
                Location = new Point(25, 150),
                Size = new Size(300, 20)
            };

            lblBalanceValue = new Label
            {
                Text = $"${account.Balance:N2}",
                Font = new Font("Segoe UI", 36, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 175),
                Size = new Size(400, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // 5. Account Type & Limit Grid
            lblTypeLabel = new Label { Text = "ACCOUNT TYPE", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = SlateGray, Location = new Point(25, 260), Size = new Size(150, 20) };
            lblTypeValue = new Label { Text = "STANDARD", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = TextLight, Location = new Point(25, 280), Size = new Size(150, 25) };

            lblLimitLabel = new Label { Text = "LIMIT INFO", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = SlateGray, Location = new Point(220, 260), Size = new Size(150, 20) };
            lblLimitValue = new Label { Text = "N/A", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = TextLight, Location = new Point(220, 280), Size = new Size(150, 25) };

            // Apply specific Savings/Current Logic
            if (account is SavingsAccount savings)
            {
                lblTypeValue.Text = "SAVINGS";
                lblLimitLabel.Text = "MIN BALANCE";
                lblLimitValue.Text = $"${savings.MinimumBalance:N2}";
            }
            else if (account is CurrentAccount current)
            {
                lblTypeValue.Text = "CURRENT";
                lblLimitLabel.Text = "OVERDRAFT LIMIT";
                lblLimitValue.Text = $"${current.OverdraftLimit:N2}";
            }

            // 6. The "Return" Button
            btnClose = new Button
            {
                Text = "RETURN TO MENU",
                Size = new Size(400, 50),
                Location = new Point(20, 370),
                BackColor = AccentGreen,
                ForeColor = PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            // 7. Assembler
            cardPanel.Controls.AddRange(new Control[] {
                accentLine, lblTitle, lblAccountNumber, lblHolderName, line,
                lblTotalLabel, lblBalanceValue, lblTypeLabel, lblTypeValue,
                lblLimitLabel, lblLimitValue, btnClose
            });

            this.Controls.Add(cardPanel);
        }

        private void BalanceForm_Paint(object sender, PaintEventArgs e)
        {
            // Fixed Border Logic: No gaps at corners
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
    }
}