using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MunicipalReporterApp
{
    public partial class EventsForm : Form
    {
        private readonly Form _mainForm;

        // ======== DATA STRUCTURES ========
        private List<EventItem> eventsList = new List<EventItem>();
        private Queue<EventItem> recentEvents = new Queue<EventItem>();
        private HashSet<string> categories = new HashSet<string>();
        private Dictionary<string, int> searchFrequency = new Dictionary<string, int>();

        // ======== SEARCH HISTORY VARIABLES ========
        private List<string> searchHistory = new List<string>();
        private FlowLayoutPanel historyPanel;
        private const int MAX_HISTORY_ITEMS = 10;

        // ======== UI CONTROLS ========
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private ComboBox cmbSort;
        private FlowLayoutPanel eventGrid;
        private Button btnBack;
        private Button btnToggleView;
        private Button btnExportCsv;
        private DataGridView dgvEvents;
        private bool showingGrid = false;

        public EventsForm(Form mainForm)
        {
            _mainForm = mainForm;
            InitializeComponent();
            PopulateSampleEvents();
            RenderEvents();
        }

        // ======== INITIALIZE COMPONENTS ========
        private void InitializeComponent()
        {
            Text = "Municipal Reporter — Local Events & Announcements";
            MinimumSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackColor = Color.White;

            Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    ClientRectangle,
                    Color.FromArgb(200, 230, 255),
                    Color.FromArgb(30, 120, 180),
                    90F))
                {
                    e.Graphics.FillRectangle(brush, ClientRectangle);
                }
            };

            // ======== MAIN CONTAINER WITH SPLIT ========
            var mainSplitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 70, // Top part for search
                FixedPanel = FixedPanel.Panel1,
                SplitterWidth = 1
            };
            Controls.Add(mainSplitContainer);

            // ======== TOP PANEL: SEARCH CONTROLS ========
            var topPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 10, 20, 10),
                RowCount = 1,
                ColumnCount = 1
            };
            mainSplitContainer.Panel1.Controls.Add(topPanel);

            var searchPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight
            };

            txtSearch = new TextBox()
            {
                Text = "Search by keyword...",
                ForeColor = Color.Gray,
                Width = 240
            };
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "Search by keyword...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Search by keyword...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };
            txtSearch.TextChanged += (s, e) =>
            {
                if (txtSearch.Focused && txtSearch.ForeColor == Color.Gray) return;
                FilterEvents();
            };

            cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            cmbCategory.SelectedIndexChanged += (s, e) => FilterEvents();

            cmbSort = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            cmbSort.Items.AddRange(new[] { "Sort by Date", "Sort by Name" });
            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += (s, e) => FilterEvents();

            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(cmbCategory);
            searchPanel.Controls.Add(cmbSort);
            topPanel.Controls.Add(searchPanel, 0, 0);

            // ======== BOTTOM PANEL: CONTENT AREA ========
            var contentSplitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 800, // Main content area
                SplitterWidth = 1
            };
            mainSplitContainer.Panel2.Controls.Add(contentSplitContainer);

            // ======== LEFT PANEL: MAIN CONTENT ========
            var leftPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5),
                RowCount = 2,
                ColumnCount = 1
            };
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            contentSplitContainer.Panel1.Controls.Add(leftPanel);

            // ======== RIGHT PANEL: SEARCH HISTORY ========
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 255),
                Padding = new Padding(10),
                Width = 250
            };
            contentSplitContainer.Panel2.Controls.Add(rightPanel);

            // ======== EVENT GRID PANEL ========
            eventGrid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 255, 255)
            };
            leftPanel.Controls.Add(eventGrid, 0, 0);

            // ======== DATAGRIDVIEW ========
            dgvEvents = new DataGridView
            {
                Dock = DockStyle.Fill,
                Visible = false,
                AutoGenerateColumns = false,
                ReadOnly = true,
                BackgroundColor = Color.White
            };
            dgvEvents.Columns.Add("Title", "Title");
            dgvEvents.Columns.Add("Category", "Category");
            dgvEvents.Columns.Add("Date", "Date");
            dgvEvents.Columns.Add("Description", "Description");
            dgvEvents.Columns.Add("Has Image", "Has Image");
            leftPanel.Controls.Add(dgvEvents, 0, 0);

            // ======== FOOTER BUTTONS ========
            var footerPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(5)
            };

            btnBack = new Button
            {
                Text = "Back",
                Width = 100,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => { this.Close(); _mainForm?.Show(); };

            btnToggleView = new Button
            {
                Text = "Toggle View",
                Width = 120,
                BackColor = Color.FromArgb(0, 160, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnToggleView.Click += (s, e) => ToggleView();

            btnExportCsv = new Button
            {
                Text = "Export CSV",
                Width = 120,
                BackColor = Color.FromArgb(255, 165, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExportCsv.Click += (s, e) => ExportToCsv();

            footerPanel.Controls.Add(btnBack);
            footerPanel.Controls.Add(btnToggleView);
            footerPanel.Controls.Add(btnExportCsv);
            leftPanel.Controls.Add(footerPanel, 0, 1);

            // ======== SEARCH HISTORY PANEL ========
            InitializeHistoryPanel(rightPanel);

            // Handle resize to adjust history items width
            this.Resize += (s, e) =>
            {
                if (historyPanel != null)
                {
                    foreach (Control control in historyPanel.Controls)
                    {
                        if (control is Panel panel)
                        {
                            panel.Width = historyPanel.Width - 25;
                        }
                    }
                }
            };
        }

        // ======== INITIALIZE SEARCH HISTORY PANEL ========
        private void InitializeHistoryPanel(Panel container)
        {
            var historyContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 245, 255)
            };

            var lblTitle = new Label
            {
                Text = "Search History",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 80, 160),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var btnClearHistory = new Button
            {
                Text = "Clear All",
                Width = 80,
                Height = 25,
                BackColor = Color.FromArgb(220, 80, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8F)
            };
            btnClearHistory.FlatAppearance.BorderSize = 0;
            btnClearHistory.Click += (s, e) => ClearSearchHistory();

            var titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(5)
            };
            titlePanel.Controls.Add(btnClearHistory);
            titlePanel.Controls.Add(lblTitle);

            historyPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(5),
                BackColor = Color.Transparent
            };

            historyContainer.Controls.Add(historyPanel);
            historyContainer.Controls.Add(titlePanel);

            container.Controls.Add(historyContainer);
            UpdateHistoryDisplay();
        }

        // ======== LOAD IMAGES FROM FOLDER ========
        private Image LoadImageFromFolder(string fileName)
        {
            try
            {
                string imagePath = Path.Combine(Application.StartupPath, "Images", fileName);
                if (File.Exists(imagePath))
                {
                    // Load the image and create a copy to avoid file locking
                    using (var originalImage = Image.FromFile(imagePath))
                    {
                        return new Bitmap(originalImage);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading image {fileName}: {ex.Message}");
                return null;
            }
        }

        // ======== CREATE FALLBACK IMAGE ========
        private Bitmap CreateFallbackImage(string eventName, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font("Arial", 10, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                // Create a gradient background
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.LightBlue,
                    Color.SteelBlue,
                    45F))
                {
                    g.FillRectangle(brush, 0, 0, width, height);
                }

                // Add border
                using (Pen pen = new Pen(Color.DarkBlue, 2))
                {
                    g.DrawRectangle(pen, 1, 1, width - 3, height - 3);
                }

                // Add text
                g.DrawString(eventName, font, Brushes.White, new RectangleF(5, 5, width - 10, height - 10), sf);
            }
            return bmp;
        }

        // ======== POPULATE SAMPLE EVENTS ========
        private void PopulateSampleEvents()
        {
            string[] sampleCategories = { "Community", "Environment", "Safety", "Health", "Education" };
            string[] sampleNames = {
                "Town Hall Meeting", "Clean-Up Drive", "Water Awareness", "School Renovation", "Health Checkup",
                "Recycling Workshop", "Safety Seminar", "Art Festival", "Farmers Market", "Youth Leadership Camp",
                "Fire Safety Drill", "Tree Planting", "Library Opening", "Community Dance", "Job Fair"
            };

            // Create Images directory if it doesn't exist
            string imagesDirectory = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(imagesDirectory))
            {
                Directory.CreateDirectory(imagesDirectory);
            }

            // Get available image files
            string[] imageFiles = Directory.GetFiles(imagesDirectory, "*.jpg")
                                          .Concat(Directory.GetFiles(imagesDirectory, "*.png"))
                                          .Concat(Directory.GetFiles(imagesDirectory, "*.jpeg"))
                                          .ToArray();

            Random rand = new Random();
            for (int i = 0; i < sampleNames.Length; i++)
            {
                string category = sampleCategories[rand.Next(sampleCategories.Length)];
                DateTime date = DateTime.Today.AddDays(rand.Next(1, 30));

                // Load image - try to use available images or create fallback
                Image img = null;

                if (imageFiles.Length > 0)
                {
                    // Use modulo to cycle through available images
                    string imageFile = imageFiles[i % imageFiles.Length];
                    img = LoadImageFromFolder(Path.GetFileName(imageFile));
                }

                // Fallback if no image loaded
                if (img == null)
                {
                    img = CreateFallbackImage(sampleNames[i], 200, 140);
                }

                var item = new EventItem
                {
                    Title = sampleNames[i],
                    Date = date,
                    Category = category,
                    Description = $"Join us for {sampleNames[i]} in the {category} category. This event will take place on {date:MMMM dd, yyyy}.",
                    Image = img
                };

                eventsList.Add(item);
                categories.Add(category);
            }

            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All");
            foreach (var cat in categories)
                cmbCategory.Items.Add(cat);
            cmbCategory.SelectedIndex = 0;
        }

        // ======== RENDER EVENTS (CARD VIEW) ========
        private void RenderEvents()
        {
            RenderEvents(eventsList);
        }

        private void RenderEvents(List<EventItem> eventsToRender)
        {
            eventGrid.Controls.Clear();

            foreach (var ev in eventsToRender)
                eventGrid.Controls.Add(CreateEventCard(ev));
        }

        // ======== CREATE EVENT CARD ========
        private Panel CreateEventCard(EventItem ev)
        {
            var panel = new Panel
            {
                Width = 220,
                Height = 300, // Increased height to better accommodate content
                Margin = new Padding(10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            // PictureBox for the event image
            var pic = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 140,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Set the image - handle null case
            if (ev.Image != null)
            {
                pic.Image = ev.Image;
            }
            else
            {
                pic.Image = CreateFallbackImage(ev.Title, 200, 140);
            }

            // Title label
            var lblTitle = new Label
            {
                Text = ev.Title,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI Semibold", 11F),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(0, 100, 180),
                Height = 28,
                Padding = new Padding(2)
            };

            // Date label
            var lblDate = new Label
            {
                Text = ev.Date.ToString("dd MMM yyyy"),
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 20
            };

            // Category label
            var lblCategory = new Label
            {
                Text = $"Category: {ev.Category}",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 18
            };

            // Description label
            var lblDesc = new Label
            {
                Text = ev.Description,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(5, 2, 5, 2)
            };

            // Add hover effect
            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = Color.FromArgb(245, 250, 255);
                panel.BorderStyle = BorderStyle.Fixed3D;
            };
            panel.MouseLeave += (s, e) =>
            {
                panel.BackColor = Color.White;
                panel.BorderStyle = BorderStyle.FixedSingle;
            };

            // Add controls in correct order (bottom to top)
            panel.Controls.Add(lblDesc);
            panel.Controls.Add(lblCategory);
            panel.Controls.Add(lblDate);
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(pic);

            return panel;
        }

        // ======== FILTER EVENTS + RECOMMENDATIONS ========
        private void FilterEvents()
        {
            string search = txtSearch.Text.Trim().ToLower();
            string selectedCategory = cmbCategory.SelectedItem?.ToString();

            // Update search frequency and history
            if (!string.IsNullOrEmpty(search) && search != "search by keyword...")
            {
                if (!searchFrequency.ContainsKey(search))
                    searchFrequency[search] = 0;
                searchFrequency[search]++;

                // Add to search history
                AddToSearchHistory(search);
            }

            // Apply filters
            var filtered = eventsList.Where(ev =>
                (string.IsNullOrWhiteSpace(search) ||
                 search == "search by keyword..." ||
                 ev.Title.ToLower().Contains(search) ||
                 ev.Description.ToLower().Contains(search)) &&
                (selectedCategory == "All" || ev.Category == selectedCategory));

            // Apply sorting
            IEnumerable<EventItem> sortedEvents;
            if (cmbSort.SelectedIndex == 1) // Sort by Name
                sortedEvents = filtered.OrderBy(x => x.Title);
            else // Sort by Date (default)
                sortedEvents = filtered.OrderBy(x => x.Date);

            var filteredList = sortedEvents.ToList();

            // Clear and render filtered events
            eventGrid.Controls.Clear();

            if (showingGrid)
            {
                // Update DataGridView
                dgvEvents.Rows.Clear();
                foreach (var ev in filteredList)
                {
                    string hasImage = ev.Image != null ? "Yes" : "No";
                    dgvEvents.Rows.Add(ev.Title, ev.Category, ev.Date.ToString("dd MMM yyyy"), ev.Description, hasImage);
                }
            }
            else
            {
                // Render cards
                foreach (var ev in filteredList)
                    eventGrid.Controls.Add(CreateEventCard(ev));

                // Show recommendations if there's a search
                if (!string.IsNullOrEmpty(search) && search != "search by keyword...")
                    ShowRecommendations(search);
            }
        }

        // ======== SHOW RECOMMENDATIONS ========
        private void ShowRecommendations(string currentSearch)
        {
            if (string.IsNullOrEmpty(currentSearch)) return;

            var recommended = eventsList
                .Where(e => (e.Title.ToLower().Contains(currentSearch) ||
                           e.Category.ToLower().Contains(currentSearch) ||
                           e.Description.ToLower().Contains(currentSearch)) &&
                           !eventGrid.Controls.OfType<Panel>().Any(p =>
                               p.Controls.OfType<Label>().Any(l => l.Text == e.Title)))
                .Take(2)
                .ToList();

            if (recommended.Any())
            {
                Label lblRec = new Label()
                {
                    Text = "Recommended for you based on your search:",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.DarkSlateGray,
                    Height = 30,
                    Width = eventGrid.Width - 40,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                eventGrid.Controls.Add(lblRec);

                foreach (var ev in recommended)
                    eventGrid.Controls.Add(CreateEventCard(ev));
            }
        }

        // ======== TOGGLE BETWEEN CARD AND GRID VIEW ========
        private void ToggleView()
        {
            showingGrid = !showingGrid;
            eventGrid.Visible = !showingGrid;
            dgvEvents.Visible = showingGrid;

            // Refresh the current filter in the appropriate view
            FilterEvents();
        }

        // ======== EXPORT TO CSV ========
        private void ExportToCsv()
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                FileName = "EventsExport.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Title,Category,Date,Description");

                foreach (var ev in eventsList)
                {
                    sb.AppendLine($"\"{ev.Title}\",\"{ev.Category}\",\"{ev.Date:dd MMM yyyy}\",\"{ev.Description}\"");
                }

                File.WriteAllText(sfd.FileName, sb.ToString());
                MessageBox.Show("Events exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ======== SEARCH HISTORY METHODS ========
        private void AddToSearchHistory(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm) ||
                searchTerm == "search by keyword..." ||
                searchHistory.Contains(searchTerm, StringComparer.OrdinalIgnoreCase))
                return;

            // Add to beginning of list (most recent first)
            searchHistory.Insert(0, searchTerm);

            // Limit history size
            if (searchHistory.Count > MAX_HISTORY_ITEMS)
            {
                searchHistory.RemoveAt(searchHistory.Count - 1);
            }

            UpdateHistoryDisplay();
        }

        private void UpdateHistoryDisplay()
        {
            historyPanel.Controls.Clear();

            if (searchHistory.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "No search history yet",
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                    Width = historyPanel.Width - 20,
                    Height = 30,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                historyPanel.Controls.Add(lblEmpty);
                return;
            }

            foreach (var searchTerm in searchHistory)
            {
                var historyItem = CreateHistoryItem(searchTerm);
                historyPanel.Controls.Add(historyItem);
            }
        }

        private Panel CreateHistoryItem(string searchTerm)
        {
            var panel = new Panel
            {
                Width = historyPanel.Width - 25,
                Height = 35,
                Margin = new Padding(0, 2, 0, 2),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            var lblSearch = new Label
            {
                Text = searchTerm,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(0, 100, 180),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            lblSearch.Click += (s, e) => UseSearchFromHistory(searchTerm);

            var btnRemove = new Button
            {
                Text = "×",
                Width = 25,
                Height = 25,
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Gray,
                BackColor = Color.Transparent
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += (s, e) => RemoveFromHistory(searchTerm);

            panel.Controls.Add(btnRemove);
            panel.Controls.Add(lblSearch);

            // Hover effects
            panel.MouseEnter += (s, e) =>
            {
                panel.BackColor = Color.FromArgb(240, 248, 255);
                lblSearch.ForeColor = Color.FromArgb(0, 70, 150);
            };
            panel.MouseLeave += (s, e) =>
            {
                panel.BackColor = Color.White;
                lblSearch.ForeColor = Color.FromArgb(0, 100, 180);
            };

            return panel;
        }

        private void UseSearchFromHistory(string searchTerm)
        {
            txtSearch.Text = searchTerm;
            txtSearch.ForeColor = Color.Black;
            FilterEvents();
        }

        private void RemoveFromHistory(string searchTerm)
        {
            searchHistory.RemoveAll(term => term.Equals(searchTerm, StringComparison.OrdinalIgnoreCase));
            UpdateHistoryDisplay();
        }

        private void ClearSearchHistory()
        {
            if (searchHistory.Count > 0)
            {
                var result = MessageBox.Show("Clear all search history?", "Clear History",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    searchHistory.Clear();
                    UpdateHistoryDisplay();
                }
            }
        }

        // ======== EVENT MODEL ========
        public class EventItem
        {
            public string Title { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public DateTime Date { get; set; }
            public Image Image { get; set; }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _mainForm?.Show();
        }
    }
}