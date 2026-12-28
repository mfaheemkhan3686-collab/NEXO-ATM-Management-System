using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Data;

namespace ATMSimulator.Forms
{
    public class CreateAccountForm : Form
    {
        private Label lblNexo, lblSubTitle;
        private TextBox txtAccountNumber, txtHolderName, txtPIN, txtConfirmPIN, txtInitialBalance, txtSecretAnimal;
        private ComboBox cmbAccountType;
        private Button btnCreate, btnCancel, btnExit;
        private Panel cardPanel;
        private DatabaseHelper dbHelper;
        private Timer animationTimer;
        private int pulseStep = 0;

        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);
        private readonly Color CardBack = Color.FromArgb(47, 54, 64);
        private readonly Color TextDim = Color.FromArgb(150, 150, 150);

        public CreateAccountForm(DatabaseHelper dbHelper)
        {
            this.dbHelper = dbHelper;
            InitializeComponents();

            animationTimer = new Timer { Interval = 20 };
            animationTimer.Tick += (s, e) => {
                pulseStep += 5;
                double factor = (Math.Sin(pulseStep * Math.PI / 180.0) + 1) / 2.0;
                lblNexo.ForeColor = Color.FromArgb((int)(255 + (AccentGreen.R - 255) * factor),
                                                 (int)(255 + (AccentGreen.G - 255) * factor),
                                                 (int)(255 + (AccentGreen.B - 255) * factor));
            };
            animationTimer.Start();
        }

        private void InitializeComponents()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PrimaryDark;
            this.WindowState = FormWindowState.Maximized;

            int screenW = Screen.PrimaryScreen.Bounds.Width;
            int screenH = Screen.PrimaryScreen.Bounds.Height;

            int cardW = (int)(screenW * 0.35);
            int cardH = (int)(screenH * 0.85);
            int margin = (int)(cardW * 0.1);
            int inputW = cardW - (margin * 2);

            cardPanel = new Panel
            {
                Size = new Size(cardW, cardH),
                BackColor = CardBack,
                Location = new Point((screenW - cardW) / 2, (screenH - cardH) / 2 + 20)
            };

            lblNexo = new Label { Text = "NEXO", Font = new Font("Segoe UI", 48, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(screenW, 80), Location = new Point(0, cardPanel.Top - 110) };
            lblSubTitle = new Label { Text = "PREMIUM REGISTRATION PORTAL", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = AccentGreen, TextAlign = ContentAlignment.MiddleCenter, Size = new Size(screenW, 30), Location = new Point(0, cardPanel.Top - 35) };

            int rowStep = cardH / 9;
            int currentY = (int)(cardH * 0.05);

            AddStyledInput("ACCOUNT NUMBER", out txtAccountNumber, "Enter 4-12 digits", ref currentY, margin, inputW, rowStep);
            AddStyledInput("FULL HOLDER NAME", out txtHolderName, "e.g. John Doe", ref currentY, margin, inputW, rowStep, useNativePlaceholder: true);

            // PIN Row
            cardPanel.Controls.Add(CreateLabel("4-DIGIT PIN", margin, currentY, inputW / 2));
            cardPanel.Controls.Add(CreateLabel("CONFIRM PIN", margin + (inputW / 2) + 10, currentY, inputW / 2));
            txtPIN = CreateUnderlineTextBox(margin, currentY + 30, (inputW / 2) - 10, "####");
            txtConfirmPIN = CreateUnderlineTextBox(margin + (inputW / 2) + 10, currentY + 30, (inputW / 2) - 10, "Confirm");
            cardPanel.Controls.AddRange(new Control[] { txtPIN, txtConfirmPIN });
            currentY += rowStep;

            // Security Animal
            AddStyledInput("SECURITY: FAVORITE ANIMAL", out txtSecretAnimal, "e.g. Tiger", ref currentY, margin, inputW, rowStep);

            // Category Row
            cardPanel.Controls.Add(CreateLabel("ACCOUNT CATEGORY", margin, currentY));
            cmbAccountType = new ComboBox
            {
                Location = new Point(margin, currentY + 30),
                Size = new Size(inputW, 40),
                Font = new Font("Segoe UI", 14),
                BackColor = PrimaryDark,
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbAccountType.Items.AddRange(new object[] { "Savings", "Current" });
            cmbAccountType.SelectedIndex = 0;
            cardPanel.Controls.Add(cmbAccountType);
            currentY += rowStep;

            AddStyledInput("INITIAL DEPOSIT ($)", out txtInitialBalance, "Min $500", ref currentY, margin, inputW, rowStep);

            btnCreate = new Button
            {
                Text = "ACTIVATE ACCOUNT",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = AccentGreen,
                ForeColor = PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(inputW, 60),
                Location = new Point(margin, currentY + 10),
                Cursor = Cursors.Hand
            };
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Click += BtnCreate_Click;
            cardPanel.Controls.Add(btnCreate);

            btnCancel = new Button
            {
                Text = "BACK TO LOGIN",
                Font = new Font("Segoe UI", 10, FontStyle.Underline),
                ForeColor = Color.DarkGray,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(inputW, 30),
                Location = new Point(margin, cardH - 50),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => this.Close();
            cardPanel.Controls.Add(btnCancel);

            btnExit = new Button { Text = "✕", Font = new Font("Arial", 16, FontStyle.Bold), ForeColor = Color.White, Size = new Size(50, 50), Location = new Point(screenW - 60, 10), FlatStyle = FlatStyle.Flat };
            btnExit.Click += (s, e) => Application.Exit();

            this.Controls.AddRange(new Control[] { lblNexo, lblSubTitle, cardPanel, btnExit });
        }

        private void AddStyledInput(string label, out TextBox tb, string hint, ref int y, int x, int w, int step, bool useNativePlaceholder = false)
        {
            cardPanel.Controls.Add(CreateLabel(label, x, y, w));
            tb = CreateUnderlineTextBox(x, y + 30, w, hint, useNativePlaceholder);
            cardPanel.Controls.Add(tb);
            y += step;
        }

        private Label CreateLabel(string text, int x, int y, int w = 300) => new Label { Text = text, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = AccentGreen, Location = new Point(x, y), Size = new Size(w, 20) };

        private TextBox CreateUnderlineTextBox(int x, int y, int w, string hint, bool useNativePlaceholder = false)
        {
            TextBox tb = new TextBox { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 14), BackColor = CardBack, ForeColor = TextDim, Text = hint, BorderStyle = BorderStyle.None };
            if (useNativePlaceholder)
            {
                // A hint is presentation only, never stored as a customer's name.
                tb.Text = string.Empty;
                tb.PlaceholderText = hint;
                tb.ForeColor = Color.White;
            }
            else
            {
                tb.Enter += (s, e) => { if (tb.Text == hint) { tb.Text = ""; tb.ForeColor = Color.White; if (hint == "####" || hint == "Confirm") tb.PasswordChar = '●'; } };
                tb.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = hint; tb.ForeColor = TextDim; tb.PasswordChar = '\0'; } };
            }
            Panel line = new Panel { Size = new Size(w, 2), Location = new Point(x, y + 35), BackColor = Color.Gray };
            cardPanel.Controls.Add(line);
            return tb;
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            string accNo = txtAccountNumber.Text.Trim();
            string name = txtHolderName.Text.Trim();
            string pin = txtPIN.Text.Trim();
            string confirmPin = txtConfirmPIN.Text.Trim();
            string animal = txtSecretAnimal.Text.Trim();
            string accType = cmbAccountType.SelectedItem?.ToString() ?? "Savings";

            if (string.IsNullOrEmpty(accNo) || accNo == "Enter 4-12 digits" || animal == "e.g. Tiger" || string.IsNullOrEmpty(animal))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (pin != confirmPin || pin == "####" || pin == "" || pin == "Confirm")
            {
                MessageBox.Show("PINs do not match or are invalid.");
                return;
            }

            if (!decimal.TryParse(txtInitialBalance.Text, out decimal initialBalance) || initialBalance < 500)
            {
                MessageBox.Show("Initial deposit must be at least $500.");
                return;
            }

            // Sync with DB: 6 parameters
            bool success = dbHelper.CreateAccount(accNo, name, pin, accType, initialBalance, animal);

            if (success)
            {
                dbHelper.AddTransaction(accNo, "Initial Deposit", initialBalance);
                MessageBox.Show("Account Successfully Activated!", "NEXO Success");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Account number might already exist.");
            }
        }
    }
}