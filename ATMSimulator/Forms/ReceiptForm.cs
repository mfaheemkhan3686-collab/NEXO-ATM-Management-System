using System;
using System.Drawing;
using System.Windows.Forms;

namespace ATMSimulator.Forms
{
    partial class ReceiptForm : Form
    {
        public ReceiptForm(string transactionType, string accNo, decimal amount, decimal balance)
        {
            this.Size = new Size(350, 500);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterParent;

            // Header - NEXO Branding
            Label lblBrand = new Label
            {
                Text = "NEXO BANKING",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 39, 46),
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Dotted Line
            Label lblDivider1 = new Label
            {
                Text = "------------------------------------------",
                Font = new Font("Consolas", 10),
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Transaction Details Panel
            Panel detailsPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 10, 30, 10) };

            string receiptText =
                $"DATE: {DateTime.Now:MM/dd/yyyy}\n" +
                $"TIME: {DateTime.Now:HH:mm:ss}\n\n" +
                $"TERMINAL: NEXO-ATM-042\n" +
                $"ACC NO: ****{accNo.Substring(Math.Max(0, accNo.Length - 4))}\n" +
                $"TYPE: {transactionType.ToUpper()}\n\n" +
                $"AMOUNT: ${amount:N2}\n" +
                $"--------------------------\n" +
                $"NEW BALANCE: ${balance:N2}\n\n" +
                $"THANK YOU FOR CHOOSING NEXO!";

            Label lblContent = new Label
            {
                Text = receiptText,
                Font = new Font("Consolas", 11),
                ForeColor = Color.Black,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft
            };
            detailsPanel.Controls.Add(lblContent);

            // Close Button
            Button btnClose = new Button
            {
                Text = "CLOSE RECEIPT",
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(11, 232, 129),
                ForeColor = Color.FromArgb(30, 39, 46),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(detailsPanel);
            this.Controls.Add(lblDivider1);
            this.Controls.Add(lblBrand);
            this.Controls.Add(btnClose);

            // Add a slight drop shadow effect (border)
            this.Paint += (s, e) => {
                e.Graphics.DrawRectangle(new Pen(Color.Gray, 2), 0, 0, this.Width - 1, this.Height - 1);
            };
        }
    }
}