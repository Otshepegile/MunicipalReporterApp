using MunicipalReporterApp.Data;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalReporterApp
{
    public partial class Form1 : Form
    {
        private IssueRepository _repo = new IssueRepository();

        public Form1()
        {
            InitializeComponent();

            // Hook up buttons
            button1.Click += Button1_Click; // Exit app
            button2.Click += Button2_Click; // Report Issues
            button3.Click += Button3_Click; // Events
            button5.Click += Button5_Click; // View Issues

            // ADD THIS LINE - Hook up button4 for Service Request Status
            button4.Click += button4_Click; // Service Request Status
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Exit application
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            var reportForm = new ReportIssueForm(_repo);
            reportForm.Show();
            this.Hide(); // Hide main form
            reportForm.FormClosed += (s, args) => this.Show(); // Show main form when child closes
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            var eventsForm = new EventsForm(this);
            eventsForm.Show();
            this.Hide();
            eventsForm.FormClosed += (s, args) => this.Show();
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            var viewForm = new ViewIssues(_repo, this);
            viewForm.Show();
            this.Hide();
            viewForm.FormClosed += (s, args) => this.Show();
        }

        // ADD THIS NEW METHOD - Service Request Status button handler
        private void button4_Click(object sender, EventArgs e)
        {
            // Create and show the Service Request Status form
            var serviceStatusForm = new ServiceRequestStatusForm();
            serviceStatusForm.Show();
            this.Hide(); // Hide main form
            serviceStatusForm.FormClosed += (s, args) => this.Show(); // Show main form when child closes
        }


        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Create a linear gradient background
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(80, 200, 120), // light green
                Color.FromArgb(0, 128, 64),   // darker green
                45f)) // angle in degrees
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

    }
}