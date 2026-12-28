using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using ATMSimulator.Data;

namespace ATMSimulator.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView grid;
        private Label lblTotalUsers, lblTotalBalance;

        // Theme Colors
        private readonly Color PrimaryDark = Color.FromArgb(30, 39, 46);
        private readonly Color AccentGreen = Color.FromArgb(11, 232, 129);
        private readonly Color CardBack = Color.FromArgb(47, 54, 64);
        private readonly Color NexoGold = Color.FromArgb(255, 215, 0);

        public AdminDashboardForm(DatabaseHelper db)
        {
            this.dbHelper = db;
            InitializeEnhancedUI();
            LoadData();
        }

        private void InitializeEnhancedUI()
        {
            // Form Setup
            this.Text = "NEXO | Administrator Command Center";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = PrimaryDark;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // 1. Header Section
            Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(20, 25, 30) };
            Label lblHeader = new Label
            {
                Text = "SYSTEM USER MANAGEMENT",
                ForeColor = NexoGold,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(lblHeader);

            // 2. The Grid (Table)
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = PrimaryDark,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowTemplate = { Height = 35 },
                GridColor = Color.FromArgb(60, 60, 60),
                ColumnHeadersHeight = 45
            };

            // Grid Styling
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = CardBack;
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = AccentGreen;
            grid.DefaultCellStyle.SelectionForeColor = PrimaryDark;

            // 3. Footer / Summary Panel
            Panel footerPanel = new Panel { Dock = DockStyle.Bottom, Height = 120, BackColor = Color.FromArgb(20, 25, 30) };

            lblTotalUsers = new Label { Text = "Users: 0", ForeColor = Color.White, Location = new Point(30, 20), AutoSize = true, Font = new Font("Segoe UI", 12) };
            lblTotalBalance = new Label { Text = "Total Liquidity: $0.00", ForeColor = AccentGreen, Location = new Point(30, 50), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };

            // 4. Buttons
            Button btnDelete = CreateStyledButton("DELETE ACCOUNT", Color.Crimson, 750);
            btnDelete.Click += (s, e) => HandleDelete();

            Button btnRefresh = CreateStyledButton("REFRESH", Color.FromArgb(50, 50, 50), 580);
            btnRefresh.Click += (s, e) => LoadData();

            Button btnLogout = CreateStyledButton("EXIT ADMIN", Color.DarkSlateGray, 410);
            btnLogout.Click += (s, e) => this.Close();

            footerPanel.Controls.AddRange(new Control[] { lblTotalUsers, lblTotalBalance, btnDelete, btnRefresh, btnLogout });

            // Assemble
            this.Controls.Add(grid);
            this.Controls.Add(headerPanel);
            this.Controls.Add(footerPanel);
        }

        private Button CreateStyledButton(string text, Color backColor, int x)
        {
            return new Button
            {
                Text = text,
                Size = new Size(160, 50),
                Location = new Point(x, 35),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadData()
        {
            DataTable dt = dbHelper.GetAllAccounts();
            grid.DataSource = dt;

            // Calculate Statistics
            lblTotalUsers.Text = $"Total Registered Clients: {dt.Rows.Count}";
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["Balance"]);
            }
            lblTotalBalance.Text = $"Total System Liquidity: {total:C2}";
        }

        private void HandleDelete()
        {
            if (grid.SelectedRows.Count > 0)
            {
                string acc = grid.SelectedRows[0].Cells["AccountNumber"].Value.ToString();
                string name = grid.SelectedRows[0].Cells["HolderName"].Value.ToString();

                var res = MessageBox.Show($"Are you sure you want to PERMANENTLY delete {name}'s account ({acc})?",
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (res == DialogResult.Yes)
                {
                    if (dbHelper.DeleteAccount(acc))
                    {
                        MessageBox.Show("Account successfully purged from system.");
                        LoadData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user row first.");
            }
        }
    }
}