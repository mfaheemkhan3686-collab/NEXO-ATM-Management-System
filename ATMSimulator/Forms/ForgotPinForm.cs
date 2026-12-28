using System;
using System.Drawing;
using System.Windows.Forms;
using ATMSimulator.Data;

namespace ATMSimulator.Forms
{
    public partial class ForgotPinForm : Form
    {
        private DatabaseHelper dbHelper;
        private TextBox txtAccNo, txtName, txtAnimal, txtNewPin;
        private Button btnReset, btnBack;

        public ForgotPinForm(DatabaseHelper db)
        {
            this.dbHelper = db;
            InitializeComponentsManual(); // Custom UI setup
        }

        private void InitializeComponentsManual()
        {
            this.Text = "NEXO - PIN Recovery";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 39, 46);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lblTitle = new Label { Text = "RESET SECURITY PIN", ForeColor = Color.FromArgb(11, 232, 129), Font = new Font("Segoe UI", 14, FontStyle.Bold), Dock = DockStyle.Top, Height = 60, TextAlign = ContentAlignment.MiddleCenter };

            txtAccNo = CreateField("Account Number", 80);
            txtName = CreateField("Full Name", 150);
            txtAnimal = CreateField("Secret Animal (Security Answer)", 220);
            txtNewPin = CreateField("Enter New 4-Digit PIN", 290);
            txtNewPin.PasswordChar = '●';

            btnReset = new Button { Text = "RESET PIN", Top = 360, Left = 50, Width = 300, Height = 45, BackColor = Color.FromArgb(11, 232, 129), FlatStyle = FlatStyle.Flat };
            btnReset.Click += BtnReset_Click;

            btnBack = new Button { Text = "Back to Login", Top = 415, Left = 50, Width = 300, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBack.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitle, btnReset, btnBack });
        }

        private TextBox CreateField(string placeholder, int top)
        {
            Label lbl = new Label { Text = placeholder, Top = top - 20, Left = 50, ForeColor = Color.Gray, Width = 300 };
            TextBox tb = new TextBox { Top = top, Left = 50, Width = 300, Font = new Font("Segoe UI", 12), BackColor = Color.FromArgb(47, 54, 64), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(lbl);
            this.Controls.Add(tb);
            return tb;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            string acc = txtAccNo.Text.Trim();
            string name = txtName.Text.Trim();
            string animal = txtAnimal.Text.Trim();
            string pin = txtNewPin.Text.Trim();

            if (dbHelper.VerifyAndResetPIN(acc, name, animal, pin))
            {
                MessageBox.Show("PIN successfully reset! You can now login with your new PIN.", "Success");
                this.Close();
            }
            else
            {
                MessageBox.Show("Details do not match our records. Please try again.", "Security Failed");
            }
        }

        private void ForgotPinForm_Load(object sender, EventArgs e)
        {

        }
    }
}