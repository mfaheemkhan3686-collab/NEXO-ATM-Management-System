using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using ATMSimulator.Data;
using ATMSimulator.Models;

namespace ATMSimulator.Forms
{
    public class TransactionHistoryForm : Form
    {
        private Panel cardPanel, headerPanel;
        private Label lblTitle, lblSubTitle;
        private DataGridView grid;
        private Button btnClose;

        // NEXO Theme Colors
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);
        private readonly Color CardBack = Color.FromArgb(40, 48, 56);
        private readonly Color TextLight = Color.FromArgb(210, 218, 226);
        private readonly Color GridHeader = Color.FromArgb(53, 59, 72);

        public TransactionHistoryForm(Account account, DatabaseHelper db)
        {
            InitializeComponents(account, db);
        }

        private void InitializeComponents(Account account, DatabaseHelper db)
        {
            // 1. Form Setup
            this.Size = new Size(700, 600);
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = PrimaryDark;
            this.StartPosition = FormStartPosition.CenterParent;

            // 2. Main Card Container (The outer box)
            cardPanel = new Panel
            {
                Size = new Size(640, 540),
                Location = new Point(30, 30),
                BackColor = CardBack,
                Padding = new Padding(5)
            };

            // Drawing the thick Green Border around the whole card
            cardPanel.Paint += (s, e) => {
                using (Pen pen = new Pen(AccentGreen, 3))
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, cardPanel.Width - 3, cardPanel.Height - 3);
                }
            };

            // 3. Header Section
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(47, 54, 64)
            };

            lblTitle = new Label
            {
                Text = "TRANSACTION STATEMENT",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                Size = new Size(400, 30)
            };

            lblSubTitle = new Label
            {
                Text = $"ACCOUNT: {account.AccountNumber} | {account.HolderName.ToUpper()}",
                Font = new Font("Consolas", 9),
                ForeColor = AccentGreen,
                Location = new Point(22, 45),
                Size = new Size(500, 20)
            };
            headerPanel.Controls.AddRange(new Control[] { lblTitle, lblSubTitle });

            // 4. DataGridView Setup
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = CardBack,
                BorderStyle = BorderStyle.None,
                ForeColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,

                // INTERNAL GRID LINES TURNED GREEN
                GridColor = AccentGreen,
                CellBorderStyle = DataGridViewCellBorderStyle.Single,

                RowTemplate = { Height = 40 },
                Margin = new Padding(10)
            };

            // DRAWING THE GREEN OUTLINE FOR THE TABLE AREA
            grid.Paint += (s, e) => {
                using (Pen pen = new Pen(AccentGreen, 2))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, grid.Width - 1, grid.Height - 1);
                }
            };

            // Styling Table Headers
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            // Styling Cells
            grid.DefaultCellStyle.BackColor = CardBack;
            grid.DefaultCellStyle.ForeColor = TextLight;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(72, 84, 96);
            grid.DefaultCellStyle.SelectionForeColor = AccentGreen;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Preserve the transaction amount color in both normal and selected cells.
            // Attach before binding so initial display and subsequent rebinds are covered.
            grid.DataBindingComplete += (s, e) => {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow || !grid.Columns.Contains("TransactionType") || !grid.Columns.Contains("Amount"))
                        continue;

                    string type = Convert.ToString(row.Cells["TransactionType"].Value) ?? string.Empty;
                    Color amountColor = type.IndexOf("deposit", StringComparison.OrdinalIgnoreCase) >= 0
                        ? AccentGreen
                        : Color.FromArgb(255, 107, 107);

                    row.Cells["Amount"].Style.ForeColor = amountColor;
                    row.Cells["Amount"].Style.SelectionForeColor = amountColor;
                }
            };

            // Load Data
            grid.DataSource = db.GetTransactionHistory(account.AccountNumber);

            if (grid.Columns.Contains("Amount"))
            {
                grid.Columns["Amount"].DefaultCellStyle.Format = "N2"; // Numeric format
            }

            // 5. Return Button
            btnClose = new Button
            {
                Text = "RETURN TO MENU",
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = AccentGreen,
                ForeColor = PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            // 6. Assembly
            cardPanel.Controls.Add(grid);
            cardPanel.Controls.Add(headerPanel);
            cardPanel.Controls.Add(btnClose);
            this.Controls.Add(cardPanel);

            // Outer Form Border
            this.Paint += (s, e) => {
                using (Pen pen = new Pen(AccentGreen, 2))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            };
        }
    }
}