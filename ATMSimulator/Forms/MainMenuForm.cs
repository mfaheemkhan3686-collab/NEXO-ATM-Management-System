using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ATMSimulator.Models;
using ATMSimulator.Data;

namespace ATMSimulator.Forms
{
    public class MainMenuForm : Form
    {
        private Account account;
        private DatabaseHelper dbHelper;

        private Panel mainContainer;
        private FlowLayoutPanel buttonGrid;
        private Label lblWelcome, lblBalance, lblNexoLogo;
        private Button btnLogout;
        private Panel sideLineLeft, sideLineRight;
        private Timer animationTimer;
        private int pulseStep = 0;

        // Theme Colors
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);
        private readonly Color CardBack = Color.FromArgb(47, 54, 64);
        private readonly Color LogoutRed = Color.FromArgb(255, 107, 107);
        private readonly Color TextLight = Color.FromArgb(210, 218, 226);

        public MainMenuForm(Account acc, DatabaseHelper db)
        {
            this.account = acc;
            this.dbHelper = db;
            this.DoubleBuffered = true;
            InitializeComponents();

            animationTimer = new Timer { Interval = 20 };
            //animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void InitializeComponents()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = PrimaryDark;

            int screenW = Screen.PrimaryScreen.Bounds.Width;
            int screenH = Screen.PrimaryScreen.Bounds.Height;

            mainContainer = new Panel
            {
                Size = new Size(1000, 750),
                Location = new Point((screenW - 1000) / 2, (screenH - 750) / 2),
                BackColor = Color.Transparent
            };

            // Side Bars
            sideLineLeft = new Panel { BackColor = AccentGreen, Size = new Size(10, 500), Location = new Point((screenW - 1150) / 2, (screenH - 500) / 2) };
            sideLineRight = new Panel { BackColor = AccentGreen, Size = new Size(10, 500), Location = new Point((screenW + 1150) / 2 - 10, (screenH - 500) / 2) };

            lblNexoLogo = new Label { Text = "NEXO", Font = new Font("Segoe UI", 64, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 110 };
            lblWelcome = new Label { Text = $"WELCOME BACK, {account.HolderName.ToUpper()}", Font = new Font("Consolas", 16), ForeColor = TextLight, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 40 };
            lblBalance = new Label { Text = $"AVAILABLE BALANCE: ${account.Balance:N2}", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = AccentGreen, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 60 };

            buttonGrid = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 450,
                Padding = new Padding(30, 40, 30, 20),
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                WrapContents = true
            };

            // --- Buttons Update ---
            AddMenuButton("WITHDRAW CASH", "Fast & Secure ATM Withdrawal", (s, e) => OpenForm(new WithdrawForm(account, dbHelper)));
            AddMenuButton("CHECK BALANCE", "Real-time account summary", (s, e) => OpenForm(new BalanceForm(account)));
            AddMenuButton("DEPOSIT FUNDS", "Instant cash & check deposit", (s, e) => OpenForm(new DepositForm(account, dbHelper)));
            AddMenuButton("STATEMENT", "View recent transaction logs", (s, e) => OpenForm(new TransactionHistoryForm(account, dbHelper)));

            // UPDATED LINE: Now opens the FastCashForm instead of just $100
            AddMenuButton("FAST CASH", "Select pre-defined amounts", (s, e) => OpenForm(new FastCashForm(account, dbHelper)));

            AddMenuButton("TRANSFER", "Internal Nexo Account Transfer", (s, e) => OpenForm(new TransferForm(account, dbHelper)));

            btnLogout = new Button
            {
                Text = "SECURE LOGOUT",
                Size = new Size(940, 60),
                Location = new Point(30, 660),
                BackColor = LogoutRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => this.Close();

            mainContainer.Controls.Add(btnLogout);
            mainContainer.Controls.Add(buttonGrid);
            mainContainer.Controls.Add(lblBalance);
            mainContainer.Controls.Add(lblWelcome);
            mainContainer.Controls.Add(lblNexoLogo);

            this.Controls.Add(mainContainer);
            this.Controls.Add(sideLineLeft);
            this.Controls.Add(sideLineRight);
        }

        private void AddMenuButton(string title, string sub, EventHandler action)
        {
            Panel p = new Panel { Size = new Size(415, 110), Margin = new Padding(20, 10, 20, 10), BackColor = CardBack, Cursor = Cursors.Hand };

            Label l1 = new Label { Text = title, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = AccentGreen, Location = new Point(25, 25), AutoSize = true, BackColor = Color.Transparent };
            Label l2 = new Label { Text = sub, Font = new Font("Segoe UI", 9), ForeColor = Color.DarkGray, Location = new Point(27, 58), AutoSize = true, BackColor = Color.Transparent };

            p.Click += action;
            l1.Click += (s, e) => action(p, e);
            l2.Click += (s, e) => action(p, e);

            p.Paint += (s, e) => {
                using (Pen pen = new Pen(AccentGreen, 5))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            };

            p.MouseEnter += (s, e) => { p.BackColor = AccentGreen; l1.ForeColor = PrimaryDark; l2.ForeColor = PrimaryDark; };
            p.MouseLeave += (s, e) => { p.BackColor = CardBack; l1.ForeColor = AccentGreen; l2.ForeColor = Color.DarkGray; };
            l1.MouseEnter += (s, e) => { p.BackColor = AccentGreen; l1.ForeColor = PrimaryDark; l2.ForeColor = PrimaryDark; };
            l2.MouseEnter += (s, e) => { p.BackColor = AccentGreen; l1.ForeColor = PrimaryDark; l2.ForeColor = PrimaryDark; };

            p.Controls.Add(l1);
            p.Controls.Add(l2);
            buttonGrid.Controls.Add(p);
        }

        //private void AnimationTimer_Tick(object sender, EventArgs e)
        //{
        //    pulseStep += 4;
        //    if (pulseStep >= 360) pulseStep = 0;
        //    double factor = (Math.Sin(pulseStep * Math.PI / 180.0) + 1) / 2.0;
        //    int r = (int)(255 + (AccentGreen.R - 255) * factor);
        //    int g = (int)(255 + (AccentGreen.G - 255) * factor);
        //    int b = (int)(255 + (AccentGreen.B - 255) * factor);
        //    lblNexoLogo.ForeColor = Color.FromArgb(r, g, b);
        //}

        private void OpenForm(Form f)
        {
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            // Refresh account data from DB to ensure balance is current
            account = dbHelper.GetAccount(account.AccountNumber, account.PIN);
            lblBalance.Text = $"AVAILABLE BALANCE: ${account.Balance:N2}";
        }
    }
}