using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Data;
using ATMSimulator.Models;
using System.IO;

namespace ATMSimulator.Forms
{
    public class LoginForm : Form
    {
        private Label lblNexo, lblSubTitle;
        private TextBox txtAccountNumber, txtPIN;
        private Button btnLogin, btnCreateAccount, btnExit;
        private LinkLabel lnkForgot; // Added for Forgot PIN
        private Panel cardPanel, leftImagePanel, rightImagePanel;
        private DatabaseHelper dbHelper;
        private Timer animationTimer;
        private int pulseStep = 0;

        // UI Styling Colors (Keeping your originals)
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);
        private readonly Color CardBack = Color.FromArgb(47, 54, 64);
        private readonly Color TextDim = Color.FromArgb(150, 150, 150);

        public LoginForm()
        {
            dbHelper = new DatabaseHelper();
            dbHelper.InitializeDatabase();
            InitializeComponents();

            // Branding Animation
            animationTimer = new Timer { Interval = 20 };
            //animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void InitializeComponents()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PrimaryDark;
            this.WindowState = FormWindowState.Maximized;

            int screenW = Screen.PrimaryScreen.Bounds.Width;
            int screenH = Screen.PrimaryScreen.Bounds.Height;

            // 1. SIDE IMAGE PANELS
            int imgWidth = (int)(screenW * 0.25);
            string leftPath = @"E:\Fall Semester 2025\New folder (2)\New folder\project\ATM.png";
            string rightPath = @"E:\Fall Semester 2025\New folder (2)\New folder\project\ATM_Right.png";

            leftImagePanel = CreateImagePanel(0, 0, imgWidth, screenH, leftPath);
            rightImagePanel = CreateImagePanel(screenW - imgWidth, 0, imgWidth, screenH, rightPath);

            // 2. CENTRAL CARD
            int cardW = (int)(screenW * 0.30);
            int cardH = (int)(screenH * 0.60); // Slightly adjusted to fit the new link
            int margin = (int)(cardW * 0.1);
            int inputW = cardW - (margin * 2);

            cardPanel = new Panel
            {
                Size = new Size(cardW, cardH),
                BackColor = CardBack,
                Location = new Point((screenW - cardW) / 2, (screenH - cardH) / 2 + 30)
            };

            // 3. BRANDING
            lblNexo = new Label
            {
                Text = "NEXO",
                Font = new Font("Segoe UI", 64, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(screenW, 100),
                Location = new Point(0, cardPanel.Top - 140)
            };

            lblSubTitle = new Label
            {
                Text = "SECURE DIGITAL BANKING",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = AccentGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(screenW, 30),
                Location = new Point(0, cardPanel.Top - 40)
            };

            // 4. INPUTS
            int currentY = (int)(cardH * 0.15);
            int rowStep = cardH / 5;
            AddStyledInput("ACCOUNT NUMBER", out txtAccountNumber, "Enter Account Number", ref currentY, margin, inputW, rowStep);
            AddStyledInput("SECURITY PIN", out txtPIN, "Enter 4-Digit PIN", ref currentY, margin, inputW, rowStep);

            // 5. FORGOT PIN LINK (New addition to your original UI)
            lnkForgot = new LinkLabel
            {
                Text = "FORGOT PIN?",
                LinkColor = Color.LightGray,
                ActiveLinkColor = AccentGreen,
                Location = new Point(margin, currentY - 15),
                Size = new Size(inputW, 20),
                TextAlign = ContentAlignment.MiddleRight,
                LinkBehavior = LinkBehavior.HoverUnderline
            };
            lnkForgot.Click += (s, e) => { using (var f = new ForgotPinForm(dbHelper)) f.ShowDialog(); };
            cardPanel.Controls.Add(lnkForgot);

            // 6. BUTTONS
            btnLogin = new Button
            {
                Text = "SECURE LOGIN",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = AccentGreen,
                ForeColor = PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(inputW, 60),
                Location = new Point(margin, currentY + 15),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            btnCreateAccount = new Button
            {
                Text = "NEW CLIENT? REGISTER HERE",
                Font = new Font("Segoe UI", 8, FontStyle.Underline),
                ForeColor = Color.DarkGray,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(inputW, 30),
                Location = new Point(margin, cardH - 50),
                Cursor = Cursors.Hand
            };
            btnCreateAccount.Click += (s, e) => {
                this.Hide();
                using (var createForm = new CreateAccountForm(dbHelper)) { createForm.ShowDialog(); }
                this.Show();
            };

            // 7. EXIT BUTTON
            btnExit = new Button
            {
                Text = "✕",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(50, 50),
                Location = new Point(screenW - 60, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => Application.Exit();

            // ASSEMBLE
            cardPanel.Controls.AddRange(new Control[] { btnLogin, btnCreateAccount });
            this.Controls.Add(btnExit);
            this.Controls.Add(cardPanel);
            this.Controls.Add(lblNexo);
            this.Controls.Add(lblSubTitle);
            this.Controls.Add(leftImagePanel);
            this.Controls.Add(rightImagePanel);

            btnExit.BringToFront();
        }

        private Panel CreateImagePanel(int x, int y, int w, int h, string imagePath)
        {
            Panel p = new Panel
            {
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = Color.Transparent,
                BackgroundImageLayout = ImageLayout.Zoom
            };
            if (File.Exists(imagePath)) p.BackgroundImage = Image.FromFile(imagePath);
            return p;
        }

        private void AddStyledInput(string label, out TextBox tb, string hint, ref int y, int x, int w, int step)
        {
            cardPanel.Controls.Add(new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = AccentGreen,
                Location = new Point(x, y),
                Size = new Size(w, 20)
            });

            tb = new TextBox
            {
                Location = new Point(x, y + 25),
                Width = w,
                Font = new Font("Segoe UI", 14),
                BackColor = CardBack,
                ForeColor = TextDim,
                Text = hint,
                BorderStyle = BorderStyle.None
            };

            TextBox localTb = tb;
            localTb.Enter += (s, e) => {
                if (localTb.Text == hint) { localTb.Text = ""; localTb.ForeColor = Color.White; if (hint.Contains("PIN")) localTb.PasswordChar = '●'; }
            };
            localTb.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(localTb.Text)) { localTb.Text = hint; localTb.ForeColor = TextDim; localTb.PasswordChar = '\0'; }
            };

            // This is the gray underline you had in the original UI
            Panel line = new Panel { Size = new Size(w, 1), Location = new Point(x, y + 55), BackColor = Color.FromArgb(100, 100, 100) };
            cardPanel.Controls.Add(line);
            cardPanel.Controls.Add(tb);
            y += step;
        }

        //private void AnimationTimer_Tick(object sender, EventArgs e)
        //{
        //    pulseStep += 5;
        //    double factor = (Math.Sin(pulseStep * Math.PI / 180.0) + 1) / 2.0;
        //    lblNexo.ForeColor = Color.FromArgb((int)(255 + (AccentGreen.R - 255) * factor),
        //                                     (int)(255 + (AccentGreen.G - 255) * factor),
        //                                     (int)(255 + (AccentGreen.B - 255) * factor));
        //}

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string accNo = (txtAccountNumber.Text == "Enter Account Number") ? "" : txtAccountNumber.Text.Trim();
            string pin = (txtPIN.Text == "Enter 4-Digit PIN") ? "" : txtPIN.Text.Trim();

            // --- 1. ADMIN OVERRIDE ---
            if (accNo == "admin" && pin == "0000")
            {
                MessageBox.Show("ACCESS GRANTED: System Administrator", "NEXO Security", MessageBoxButtons.OK, MessageBoxIcon.Information);
                using (var admin = new AdminDashboardForm(dbHelper)) { admin.ShowDialog(); }
                ResetForm();
                return;
            }

            // --- 2. VALIDATION ---
            if (string.IsNullOrEmpty(accNo) || string.IsNullOrEmpty(pin))
            {
                MessageBox.Show("Security Alert: Access requires valid credentials.", "NEXO Security", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- 3. DATABASE CHECK ---
            Account account = dbHelper.GetAccount(accNo, pin);
            if (account != null)
            {
                string name = !string.IsNullOrEmpty(account.HolderName) ? account.HolderName : "Client";
                MessageBox.Show($"Welcome back, {name}!\nAccess Granted Successfully.", "NEXO Security", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                using (MainMenuForm menu = new MainMenuForm(account, dbHelper)) { menu.ShowDialog(); }
                this.Show();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Access Denied: Invalid Account Number or Security PIN.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            txtAccountNumber.Text = "Enter Account Number";
            txtAccountNumber.ForeColor = TextDim;
            txtPIN.Text = "Enter 4-Digit PIN";
            txtPIN.ForeColor = TextDim;
            txtPIN.PasswordChar = '\0';
        }
    }
}