using MunicipalReporterApp.Data;
using MunicipalReporterApp.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MunicipalReporterApp
{
    public partial class ViewIssues : Form
    {
        private readonly IssueRepository _repo;
        private readonly Form _mainForm;
        private ListBox lstIssues;
        private Button btnRefresh;

        public ViewIssues(IssueRepository repo, Form mainForm)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _mainForm = mainForm;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Municipal Reporter — My Reported Issues";
            MinimumSize = new Size(800, 500);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            DoubleBuffered = true; // reduces flicker on gradient

            // ✅ Gradient background
            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    this.ClientRectangle,
                    Color.FromArgb(70, 160, 100),  // darker green
                    Color.FromArgb(180, 255, 200), // light green
                    90F))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            // ✅ Layout
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(20)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // Title
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // List
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));  // Buttons

            Controls.Add(layout);

            // ✅ Title
            var lblTitle = new Label
            {
                Text = "Municipal Reported Issues",
                Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.DarkCyan
            };
            layout.Controls.Add(lblTitle, 0, 0);

            // ✅ ListBox
            lstIssues = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle
            };
            layout.Controls.Add(lstIssues, 0, 1);

            // ✅ Buttons
            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft
            };

            var btnBack = new Button
            {
                Text = "Back",
                Width = 120,
                Height = 32,
                BackColor = Color.Cyan,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => { this.Close(); _mainForm?.Show(); };

            btnRefresh = new Button
            {
                Text = "Refresh",
                Width = 120,
                Height = 32,
                BackColor = Color.LightCyan,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadIssues();

            buttonPanel.Controls.Add(btnBack);
            buttonPanel.Controls.Add(btnRefresh);
            layout.Controls.Add(buttonPanel, 0, 2);

            // ✅ Load issues initially
            LoadIssues();
        }

        private void LoadIssues()
        {
            lstIssues.Items.Clear();

            if (_repo.Issues.Count == 0)
            {
                lstIssues.Items.Add("No issues reported yet.");
                lstIssues.Enabled = false;
                return;
            }

            lstIssues.Enabled = true;
            for (int i = 0; i < _repo.Issues.Count; i++)
            {
                lstIssues.Items.Add(_repo.Issues[i]);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _mainForm?.Show();
        }
    }
}
