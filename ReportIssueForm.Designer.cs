using MunicipalReporterApp.Data;
using MunicipalReporterApp.DataStructures;
using MunicipalReporterApp.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MunicipalReporterApp
{
    public partial class ReportIssueForm : Form

    {
        private readonly IssueRepository _repo;
        private TextBox txtLocation;
        private ComboBox cboCategory;
        private RichTextBox rtbDescription;
        private ListBox lstAttachments;
        private Button btnAddAttachment;
        private Button btnSubmit;
        private Button btnBack;
        private Label lblEngagement;
        private ProgressBar progress;
        private TableLayoutPanel layout;
        private ToolTip tips;

        private readonly string[] _messages = new[]
        {
            "Great start! Add the location.",
            "Nice! Select a category so we can route it.",
            "A short description helps teams respond quickly.",
            "Attach a photo if you can — it really helps.",
            "You're almost done — hit Submit when ready."
        };

        public ReportIssueForm(IssueRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            InitializeComponent();
        }


        private void InitializeComponent()
        {
            Text = "Citizen Reporter — Report an Issue";
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            BackColor = Color.White;

            tips = new ToolTip();

            layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 8,
                Padding = new Padding(24),
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 140));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

            Controls.Add(layout);

            // Title
            var lblTitle = new Label
            {
                Text = "Report an Issue",
                Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.DarkCyan,
                
                FlatStyle = FlatStyle.Flat
            };
            layout.SetColumnSpan(lblTitle, 2);
            layout.Controls.Add(lblTitle, 0, 0);

            // Location
            var lblLocation = new Label { Text = "Location:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill };
            txtLocation = new TextBox { Dock = DockStyle.Fill, ForeColor = Color.Gray, Text = "e.g., 123 Main St, Ward 5, near the clinic" };
            txtLocation.GotFocus += (s, e) => { if (txtLocation.ForeColor == Color.Gray) { txtLocation.Text = ""; txtLocation.ForeColor = Color.Black; } };
            txtLocation.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtLocation.Text)) { txtLocation.Text = "e.g., 123 Main St, Ward 5, near the clinic"; txtLocation.ForeColor = Color.Gray; } };
            tips.SetToolTip(txtLocation, "Provide a clear location so teams can find it.");
            layout.Controls.Add(lblLocation, 0, 1);
            layout.Controls.Add(txtLocation, 1, 1);
            txtLocation.TextChanged += (s, e) => UpdateEngagement();

            // Category
            var lblCategory = new Label { Text = "Category:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill };
            cboCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Left, Width = 320 };
            cboCategory.Items.AddRange(new object[] { "Sanitation", "Roads", "Water", "Electricity", "Public Safety", "Parks & Recreation", "Other" });
            layout.Controls.Add(lblCategory, 0, 2);
            layout.Controls.Add(cboCategory, 1, 2);
            cboCategory.SelectedIndexChanged += (s, e) => UpdateEngagement();

            // Description
            var lblDescription = new Label { Text = "Description:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill };
            rtbDescription = new RichTextBox { Dock = DockStyle.Fill, ForeColor = Color.Gray, Text = "Enter a brief description of the issue..." };
            rtbDescription.GotFocus += (s, e) => { if (rtbDescription.ForeColor == Color.Gray) { rtbDescription.Text = ""; rtbDescription.ForeColor = Color.Black; } };
            rtbDescription.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(rtbDescription.Text)) { rtbDescription.Text = "Enter a brief description of the issue..."; rtbDescription.ForeColor = Color.Gray; } };
            tips.SetToolTip(rtbDescription, "Add key details: what, where, when, and any risks.");
            rtbDescription.TextChanged += (s, e) => UpdateEngagement();
            layout.Controls.Add(lblDescription, 0, 3);
            layout.Controls.Add(rtbDescription, 1, 3);

            // Attachments
            var lblAttachments = new Label { Text = "Attachments:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill };
            var attachPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            attachPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            attachPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));

            lstAttachments = new ListBox { Dock = DockStyle.Fill };
            attachPanel.Controls.Add(lstAttachments, 0, 0);

            btnAddAttachment = new Button { Text = "Add Attachment...", Dock = DockStyle.Right, Width = 150 };
            btnAddAttachment.Click += BtnAddAttachment_Click;
            tips.SetToolTip(btnAddAttachment, "Add photos (JPG/PNG) or documents (PDF/DOC).");
            attachPanel.Controls.Add(btnAddAttachment, 1, 0);

            layout.Controls.Add(lblAttachments, 0, 4);
            layout.Controls.Add(attachPanel, 1, 4);

            // Engagement label
            lblEngagement = new Label { Text = "Let’s get this report filed!", ForeColor = Color.DimGray, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            layout.SetColumnSpan(lblEngagement, 2);
            layout.Controls.Add(lblEngagement, 0, 5);

            // Progress
            progress = new ProgressBar { Dock = DockStyle.Fill, Minimum = 0, Maximum = 100, Value = 0
                 
            };
            layout.SetColumnSpan(progress, 2);
            layout.Controls.Add(progress, 0, 6);

            // Buttons row
            var buttonRow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnSubmit = new Button { Text = "Submit", Width = 120, Height = 36,
            BackColor = Color.Cyan,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnSubmit.Click += BtnSubmit_Click;

            btnBack = new Button { Text = "Back to Main Menu", Width = 160, Height = 36,
                BackColor = Color.LightCyan,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.Click += (s, e) => Close();

            buttonRow.Controls.Add(btnSubmit);
            buttonRow.Controls.Add(btnBack);

            layout.SetColumnSpan(buttonRow, 2);
            layout.Controls.Add(buttonRow, 0, 7);
        }

        private void BtnAddAttachment_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true, Filter = "Images (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|All files (*.*)|*.*" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                foreach (var file in dlg.FileNames)
                    if (!lstAttachments.Items.Contains(file))
                        lstAttachments.Items.Add(file);
                UpdateEngagement();
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (_repo == null) { MessageBox.Show("Repository not set!"); return; }

            string location = txtLocation.ForeColor == Color.Gray ? "" : txtLocation.Text.Trim();
            string category = cboCategory.SelectedItem?.ToString();
            string description = rtbDescription.ForeColor == Color.Gray ? "" : rtbDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(location)) { MessageBox.Show("Please provide the location."); txtLocation.Focus(); return; }
            if (string.IsNullOrWhiteSpace(category)) { MessageBox.Show("Please select a category."); cboCategory.DroppedDown = true; return; }
            if (string.IsNullOrWhiteSpace(description) || description.Length < 10) { MessageBox.Show("Please enter a description (min 10 chars)."); rtbDescription.Focus(); return; }

            Issue issue = new Issue
            {
                Location = location,
                Category = category,
                Description = description,
                Attachments = new MyList<string>()
            };

            foreach (string file in lstAttachments.Items)
            {
                issue.Attachments.Add(file);
            }

            _repo.Add(issue);
            MessageBox.Show($"Thank you! Your report has been submitted.\nReference: {issue.Id}\nTotal reports: {_repo.Count}");

            txtLocation.Text = "e.g., 123 Main St, Ward 5, near the clinic"; txtLocation.ForeColor = Color.Gray;
            cboCategory.SelectedIndex = -1;
            rtbDescription.Text = "Enter a brief description of the issue..."; rtbDescription.ForeColor = Color.Gray;
            lstAttachments.Items.Clear();
            UpdateEngagement();
        }


        private void UpdateEngagement()
        {
            int score = 0;
            if (!string.IsNullOrWhiteSpace(txtLocation.Text) && txtLocation.ForeColor != Color.Gray) score += 40;
            if (cboCategory.SelectedIndex >= 0) score += 25;
            if (!string.IsNullOrWhiteSpace(rtbDescription.Text) && rtbDescription.ForeColor != Color.Gray) score += Math.Min(25, rtbDescription.Text.Trim().Length / 4);
            if (lstAttachments.Items.Count > 0) score += 10;
            progress.Value = Math.Min(100, score);

            if (string.IsNullOrWhiteSpace(txtLocation.Text) || txtLocation.ForeColor == Color.Gray) lblEngagement.Text = _messages[0];
            else if (cboCategory.SelectedIndex < 0) lblEngagement.Text = _messages[1];
            else if (string.IsNullOrWhiteSpace(rtbDescription.Text) || rtbDescription.ForeColor == Color.Gray) lblEngagement.Text = _messages[2];
            else if (lstAttachments.Items.Count == 0) lblEngagement.Text = _messages[3];
            else lblEngagement.Text = _messages[4];
        }
    }
}

