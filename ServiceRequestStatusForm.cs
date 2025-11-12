using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MunicipalReporterApp
{
    public partial class ServiceRequestStatusForm : Form
    {
        private BinarySearchTree bst;
        private AVLTree avlTree;
        private RedBlackTree rbTree;
        private BasicTree<string> serviceTree;
        private BinaryTree<string> binaryTree;
        private PriorityQueue priorityQueue;
        private ServiceAreaGraph serviceGraph;
        private List<ServiceRequest> allRequests;
        private Timer animationTimer;
        private int animationOffset = 0;
        private TextBox searchBox;

        // Updated Color scheme - Dark Cyan Theme
        private readonly Color PrimaryColor = Color.FromArgb(0, 139, 139);      // Dark Cyan
        private readonly Color SecondaryColor = Color.FromArgb(32, 178, 170);   // Light Sea Green
        private readonly Color AccentColor = Color.FromArgb(0, 206, 209);       // Dark Turquoise
        private readonly Color SuccessColor = Color.FromArgb(72, 209, 204);     // Medium Turquoise
        private readonly Color WarningColor = Color.FromArgb(64, 224, 208);     // Turquoise
        private readonly Color DarkBlue = Color.FromArgb(0, 128, 128);          // Teal
        private readonly Color LightBg = Color.FromArgb(240, 255, 255);         // Azure
        private readonly Color CardColor = Color.FromArgb(220, 255, 255);       // Light Cyan

        public ServiceRequestStatusForm()
        {
            InitializeForm();
            InitializeAnimation();
            BuildForm();
            InitializeDataStructures();
            LoadSampleData();
            StyleForm();
            DisplayAllRequests();
            StartAnimations();
        }

        private void InitializeForm()
        {
            this.SuspendLayout();
            this.Text = "🏢 Municipal Services - Service Request Tracker";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = LightBg;
            this.DoubleBuffered = true;
            this.ResumeLayout(false);
        }

        private void InitializeAnimation()
        {
            animationTimer = new Timer();
            animationTimer.Interval = 50;
            animationTimer.Tick += (s, e) => { animationOffset++; this.Invalidate(); };
        }

        private void StartAnimations()
        {
            animationTimer.Start();
        }

        private void BuildForm()
        {
            this.SuspendLayout();
            this.Text = "🏢 Municipal Services - Service Request Tracker";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = LightBg;
            this.DoubleBuffered = true;

            // Header Panel
            Panel headerPanel = CreateHeaderPanel();

            // Main Content Panel
            Panel mainPanel = CreateMainPanel();

            // Navigation Panel
            Panel navPanel = CreateNavigationPanel();

            this.Controls.AddRange(new Control[] { headerPanel, mainPanel, navPanel });
            this.ResumeLayout(false);
        }

        private Panel CreateHeaderPanel()
        {
            Panel headerPanel = new Panel()
            {
                BackColor = PrimaryColor,
                Dock = DockStyle.Top,
                Height = 120,
                Padding = new Padding(20)
            };

            // Title
            Label titleLabel = new Label()
            {
                Text = "🚀 Service Request Tracker",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Subtitle
            Label subtitleLabel = new Label()
            {
                Text = "Real-time tracking with advanced data structures",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize = true,
                Location = new Point(25, 65)
            };

            // Stats Panel
            Panel statsPanel = new Panel()
            {
                BackColor = Color.FromArgb(30, 255, 255, 255),
                Size = new Size(300, 60),
                Location = new Point(800, 30),
                Padding = new Padding(10)
            };

            Label statsLabel = new Label()
            {
                Text = "📊 Live System Metrics",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(10, 10)
            };

            headerPanel.Controls.AddRange(new Control[] { titleLabel, subtitleLabel, statsPanel });
            statsPanel.Controls.Add(statsLabel);

            return headerPanel;
        }

        private Panel CreateMainPanel()
        {
            Panel mainPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            // Create tab control for different views
            TabControl mainTabControl = new TabControl()
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.FlatButtons,
                ItemSize = new Size(0, 1),
                SizeMode = TabSizeMode.Fixed,
                Padding = new Point(0, 0)
            };

            // Dashboard Tab
            TabPage dashboardTab = CreateDashboardTab();
            TabPage searchTab = CreateSearchTab();
            TabPage structuresTab = CreateDataStructuresTab();
            TabPage analyticsTab = CreateAnalyticsTab();

            mainTabControl.TabPages.AddRange(new TabPage[] { dashboardTab, searchTab, structuresTab, analyticsTab });
            mainPanel.Controls.Add(mainTabControl);

            return mainPanel;
        }

        private TabPage CreateDashboardTab()
        {
            TabPage tab = new TabPage();
            tab.Padding = new Padding(10);

            // Quick Stats Panel - FIXED: Better layout
            Panel statsPanel = CreateStatsPanel();
            statsPanel.Location = new Point(0, 0);

            // Recent Requests Panel
            Panel recentPanel = CreateRecentRequestsPanel();
            recentPanel.Location = new Point(0, 150);

            // Priority Alerts Panel
            Panel alertsPanel = CreateAlertsPanel();
            alertsPanel.Location = new Point(400, 150);

            tab.Controls.AddRange(new Control[] { statsPanel, recentPanel, alertsPanel });
            return tab;
        }

        private Panel CreateStatsPanel()
        {
            Panel panel = new Panel()
            {
                Size = new Size(1150, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // Create stat cards - FIXED: Better spacing and layout
            string[] stats = { "Total: 1,247", "Pending: 45", "Progress: 12", "Completed: 1,190", "Avg: 2.3h" };
            string[] icons = { "📊", "⏳", "🔄", "✅", "⏱️" };
            Color[] colors = { PrimaryColor, SecondaryColor, AccentColor, SuccessColor, WarningColor };

            for (int i = 0; i < stats.Length; i++)
            {
                Panel statCard = new Panel()
                {
                    Size = new Size(210, 80),
                    Location = new Point(20 + (i * 220), 20), // Better spacing
                    BackColor = colors[i],
                    Cursor = Cursors.Hand
                };

                Label iconLabel = new Label()
                {
                    Text = icons[i],
                    Font = new Font("Segoe UI", 16),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(15, 15)
                };

                Label statLabel = new Label()
                {
                    Text = stats[i],
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(45, 17)
                };

                Label descLabel = new Label()
                {
                    Text = GetStatDescription(i),
                    Font = new Font("Segoe UI", 8),
                    ForeColor = Color.FromArgb(200, 255, 255, 255),
                    AutoSize = true,
                    Location = new Point(15, 45)
                };

                // Add hover effect
                statCard.MouseEnter += (s, e) => { statCard.BackColor = ControlPaint.Dark(colors[i], 0.1f); };
                statCard.MouseLeave += (s, e) => { statCard.BackColor = colors[i]; };

                statCard.Controls.AddRange(new Control[] { iconLabel, statLabel, descLabel });
                panel.Controls.Add(statCard);
            }

            return panel;
        }

        private string GetStatDescription(int index)
        {
            switch (index)
            {
                case 0: return "Total Requests";
                case 1: return "Awaiting Action";
                case 2: return "In Progress";
                case 3: return "Successfully Resolved";
                case 4: return "Average Response Time";
                default: return "";
            }
        }

        private Panel CreateRecentRequestsPanel()
        {
            Panel panel = new Panel()
            {
                Size = new Size(380, 400),
                BackColor = CardColor
            };

            Label title = new Label()
            {
                Text = "📋 Recent Service Requests",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DarkBlue,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            // Sample recent requests list
            ListView recentList = new ListView()
            {
                View = View.Details,
                Size = new Size(350, 320),
                Location = new Point(15, 50),
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.White
            };

            recentList.Columns.Add("ID", 60);
            recentList.Columns.Add("Type", 100);
            recentList.Columns.Add("Status", 80);
            recentList.Columns.Add("Priority", 80);

            // Add sample data
            string[][] sampleData = {
                new[] {"REQ001", "Water", "Pending", "High"},
                new[] {"REQ002", "Electric", "In Progress", "Emergency"},
                new[] {"REQ003", "Waste", "Completed", "Medium"},
                new[] {"REQ004", "Road", "Pending", "High"},
                new[] {"REQ005", "Sanitation", "In Progress", "Medium"},
                new[] {"REQ006", "Water", "Completed", "Low"},
                new[] {"REQ007", "Electric", "Pending", "Medium"},
                new[] {"REQ008", "Road", "In Progress", "High"},
                new[] {"REQ009", "Sanitation", "Completed", "Low"},
                new[] {"REQ010", "Waste", "Pending", "Medium"}
            };

            foreach (var data in sampleData)
            {
                var item = new ListViewItem(data);

                // Color code by status
                if (data[2] == "Pending") item.BackColor = Color.FromArgb(255, 250, 205);
                else if (data[2] == "In Progress") item.BackColor = Color.FromArgb(205, 245, 255);
                else if (data[2] == "Completed") item.BackColor = Color.FromArgb(220, 255, 220);

                recentList.Items.Add(item);
            }

            panel.Controls.AddRange(new Control[] { title, recentList });
            return panel;
        }

        private Panel CreateAlertsPanel()
        {
            Panel panel = new Panel()
            {
                Size = new Size(380, 400),
                BackColor = CardColor
            };

            Label title = new Label()
            {
                Text = "🚨 Priority Alerts",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = DarkBlue,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            // Alerts list
            ListBox alertsList = new ListBox()
            {
                Size = new Size(350, 320),
                Location = new Point(15, 50),
                DrawMode = DrawMode.OwnerDrawVariable,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            alertsList.Items.AddRange(new object[]
            {
                "⚡ EMERGENCY: Power outage in District A",
                "💧 HIGH: Water main break on Oak Street",
                "🛣️ MEDIUM: Pothole repair needed on Highway",
                "🚛 LOW: Street cleaning scheduled for Friday",
                "💡 MEDIUM: Street light outage in Park Area"
            });

            alertsList.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    string text = alertsList.Items[e.Index].ToString();
                    Color textColor = DarkBlue;

                    if (text.Contains("EMERGENCY"))
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(255, 220, 220)), e.Bounds);
                    else if (text.Contains("HIGH"))
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(255, 240, 220)), e.Bounds);
                    else
                        e.Graphics.FillRectangle(new SolidBrush(Color.White), e.Bounds);

                    e.Graphics.DrawString(text, new Font("Segoe UI", 9), new SolidBrush(textColor), e.Bounds);
                }
                e.DrawFocusRectangle();
            };

            panel.Controls.AddRange(new Control[] { title, alertsList });
            return panel;
        }

        private TabPage CreateSearchTab()
        {
            TabPage tab = new TabPage();
            tab.Padding = new Padding(20);

            Label title = new Label()
            {
                Text = "🔍 Advanced Request Search",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DarkBlue,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Search Panel
            Panel searchPanel = new Panel()
            {
                Size = new Size(1100, 120),
                Location = new Point(20, 70),
                BackColor = CardColor,
                Padding = new Padding(20)
            };

            // FIXED: Search box with proper placeholder and name for easy access
            searchBox = new TextBox()
            {
                Name = "txtSearch",
                Size = new Size(300, 35),
                Location = new Point(20, 20),
                Font = new Font("Segoe UI", 11),
                Text = "Enter Request ID (e.g., REQ001)..."
            };

            // Set initial foreground color to indicate placeholder
            searchBox.ForeColor = Color.Gray;

            // Add event handlers for focus events
            searchBox.Enter += (sender, e) =>
            {
                if (searchBox.Text == "Enter Request ID (e.g., REQ001)...")
                {
                    searchBox.Text = "";
                    searchBox.ForeColor = Color.Black;
                }
            };

            searchBox.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(searchBox.Text))
                {
                    searchBox.Text = "Enter Request ID (e.g., REQ001)...";
                    searchBox.ForeColor = Color.Gray;
                }
            };

            Button searchBtn = CreateStyledButton("Search Database", 330, 20, 150, 35, SecondaryColor);
            searchBtn.Click += SearchBtn_Click;

            ComboBox filterCombo = new ComboBox()
            {
                Size = new Size(200, 35),
                Location = new Point(500, 20),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            filterCombo.Items.AddRange(new object[] { "All Status", "Pending", "In Progress", "Completed", "Emergency" });

            searchPanel.Controls.AddRange(new Control[] { searchBox, searchBtn, filterCombo });

            // Results Panel
            Panel resultsPanel = new Panel()
            {
                Size = new Size(1100, 400),
                Location = new Point(20, 210),
                BackColor = CardColor
            };

            tab.Controls.AddRange(new Control[] { title, searchPanel, resultsPanel });
            return tab;
        }

        private TabPage CreateDataStructuresTab()
        {
            TabPage tab = new TabPage();
            tab.Padding = new Padding(20);

            Label title = new Label()
            {
                Text = "🏗️ Data Structures Performance",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DarkBlue,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Data Structures Grid
            Panel gridPanel = new Panel()
            {
                Size = new Size(1100, 500),
                Location = new Point(20, 70),
                BackColor = Color.Transparent
            };

            // Create data structure cards
            var structures = new[]
            {
                new { Name = "🌳 Binary Search Tree", Desc = "O(log n) search", Color = PrimaryColor, Action = new Action(() => ShowBSTTraversal()) },
                new { Name = "⚖️ AVL Tree", Desc = "Self-balancing BST", Color = SecondaryColor, Action = new Action(() => ShowAVLSearch()) },
                new { Name = "🔴 Red-Black Tree", Desc = "Efficient insertions", Color = AccentColor, Action = new Action(() => ShowRedBlackTree()) },
                new { Name = "📊 Basic Tree", Desc = "Hierarchical data", Color = SuccessColor, Action = new Action(() => ShowBasicTree()) },
                new { Name = "🎯 Priority Queue", Desc = "Emergency first", Color = WarningColor, Action = new Action(() => ShowPriorityQueue()) },
                new { Name = "🗺️ Service Graph", Desc = "Optimal routing", Color = Color.FromArgb(0, 128, 128), Action = new Action(() => ShowServiceAreas()) }
            };

            for (int i = 0; i < structures.Length; i++)
            {
                int row = i / 3;
                int col = i % 3;

                Panel card = CreateStructureCard(structures[i].Name, structures[i].Desc, structures[i].Color, structures[i].Action);
                card.Location = new Point(20 + (col * 360), 20 + (row * 150));
                gridPanel.Controls.Add(card);
            }

            tab.Controls.AddRange(new Control[] { title, gridPanel });
            return tab;
        }

        private Panel CreateStructureCard(string name, string description, Color color, Action action)
        {
            Panel card = new Panel()
            {
                Size = new Size(340, 120),
                BackColor = CardColor,
                Cursor = Cursors.Hand,
                Padding = new Padding(15)
            };

            Label nameLabel = new Label()
            {
                Text = name,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(15, 15)
            };

            Label descLabel = new Label()
            {
                Text = description,
                Font = new Font("Segoe UI", 9),
                ForeColor = DarkBlue,
                AutoSize = true,
                Location = new Point(15, 45)
            };

            Label clickLabel = new Label()
            {
                Text = "Click to demonstrate →",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(15, 75)
            };

            // Hover effects
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(200, 255, 255);
                card.BorderStyle = BorderStyle.FixedSingle;
            };
            card.MouseLeave += (s, e) =>
            {
                card.BackColor = CardColor;
                card.BorderStyle = BorderStyle.None;
            };
            card.Click += (s, e) => action();

            card.Controls.AddRange(new Control[] { nameLabel, descLabel, clickLabel });
            return card;
        }

        private TabPage CreateAnalyticsTab()
        {
            TabPage tab = new TabPage();
            tab.Padding = new Padding(20);

            Label title = new Label()
            {
                Text = "📈 Performance Analytics",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = DarkBlue,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // FIXED: Analytics tab now has actual content
            Panel analyticsPanel = new Panel()
            {
                Size = new Size(1100, 500),
                Location = new Point(20, 70),
                BackColor = CardColor,
                Padding = new Padding(20)
            };

            // Analytics metrics
            string[] metrics = {
                "📊 Request Volume Trends: +15% this month",
                "⏱️  Average Resolution Time: 2.3 hours",
                "👥  Team Performance Ratings: 94% satisfaction",
                "📍  Geographic Hotspots: Area A (32% of requests)",
                "📅  Seasonal Demand Patterns: Peak in summer months",
                "💰  Cost Efficiency: 12% improvement YoY"
            };

            for (int i = 0; i < metrics.Length; i++)
            {
                Label metricLabel = new Label()
                {
                    Text = metrics[i],
                    Font = new Font("Segoe UI", 11),
                    ForeColor = DarkBlue,
                    AutoSize = true,
                    Location = new Point(20, 30 + (i * 40))
                };
                analyticsPanel.Controls.Add(metricLabel);
            }

            // Add some sample charts representation
            Label chartTitle = new Label()
            {
                Text = "📈 Monthly Performance",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = PrimaryColor,
                AutoSize = true,
                Location = new Point(400, 30)
            };
            analyticsPanel.Controls.Add(chartTitle);

            // Simple bar chart representation
            Panel chartPanel = new Panel()
            {
                Size = new Size(600, 200),
                Location = new Point(400, 70),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Sample bars
            int[] barHeights = { 80, 120, 90, 150, 110, 130 };
            Color[] barColors = { PrimaryColor, SecondaryColor, AccentColor, SuccessColor, WarningColor, DarkBlue };

            for (int i = 0; i < barHeights.Length; i++)
            {
                Panel bar = new Panel()
                {
                    Size = new Size(80, barHeights[i]),
                    Location = new Point(20 + (i * 90), 200 - barHeights[i]),
                    BackColor = barColors[i]
                };
                chartPanel.Controls.Add(bar);
            }

            analyticsPanel.Controls.Add(chartPanel);

            tab.Controls.AddRange(new Control[] { title, analyticsPanel });
            return tab;
        }

        private Panel CreateNavigationPanel()
        {
            Panel navPanel = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = DarkBlue
            };

            string[] tabs = { "📊 Dashboard", "🔍 Search", "🏗️ Data Structures", "📈 Analytics" };

            for (int i = 0; i < tabs.Length; i++)
            {
                Button tabBtn = CreateStyledButton(tabs[i], 20 + (i * 220), 15, 200, 40, PrimaryColor);
                tabBtn.Tag = i;
                tabBtn.Click += (s, e) =>
                {
                    var tabControl = this.Controls.OfType<Panel>().First(p => p.Dock == DockStyle.Fill)
                        .Controls.OfType<TabControl>().First();
                    tabControl.SelectedIndex = (int)((Button)s).Tag;
                };
                navPanel.Controls.Add(tabBtn);
            }

            return navPanel;
        }

        private Button CreateStyledButton(string text, int x, int y, int width, int height, Color color)
        {
            return new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void InitializeDataStructures()
        {
            bst = new BinarySearchTree();
            avlTree = new AVLTree();
            rbTree = new RedBlackTree();
            priorityQueue = new PriorityQueue();
            serviceGraph = new ServiceAreaGraph();
            serviceTree = new BasicTree<string>("Municipal Services");
            binaryTree = new BinaryTree<string>();
            allRequests = new List<ServiceRequest>();

            // Build basic tree structure
            BuildServiceTree();
        }

        private void BuildServiceTree()
        {
            serviceTree.AddToRoot("Water Services");
            serviceTree.AddToRoot("Electricity Services");
            serviceTree.AddToRoot("Waste Management");
            serviceTree.AddToRoot("Road Maintenance");
            serviceTree.AddToRoot("Sanitation Services");
        }

        private void LoadSampleData()
        {
            var requests = new List<ServiceRequest>
            {
                new ServiceRequest("REQ001", "John Smith", "123 Main St, Area A", ServiceType.Water, "Leaking pipe causing water damage", RequestPriority.High),
                new ServiceRequest("REQ002", "Sarah Johnson", "456 Oak Ave, Area B", ServiceType.Electricity, "Power outage affecting 50 homes", RequestPriority.Emergency),
                new ServiceRequest("REQ003", "Mike Brown", "789 Pine Rd, Area C", ServiceType.Waste, "Missed garbage collection", RequestPriority.Medium),
                new ServiceRequest("REQ004", "Lisa Davis", "321 Elm St, Area A", ServiceType.Road, "Large pothole needs repair", RequestPriority.Medium),
                new ServiceRequest("REQ005", "Tom Wilson", "654 Maple Dr, Area D", ServiceType.Sanitation, "Drainage issue causing flooding", RequestPriority.High),
                new ServiceRequest("REQ006", "Emma Roberts", "987 Birch Ln, Area B", ServiceType.Electricity, "Street light outage", RequestPriority.Low),
                new ServiceRequest("REQ007", "James Miller", "555 Cedar St, Area C", ServiceType.Water, "Low water pressure in building", RequestPriority.Medium),
                new ServiceRequest("REQ008", "Maria Garcia", "777 Spruce Ave, Area D", ServiceType.Road, "Traffic sign damaged", RequestPriority.Low),
                new ServiceRequest("REQ009", "Robert Chen", "888 Willow Way, Area A", ServiceType.Sanitation, "Illegal dumping site", RequestPriority.High),
                new ServiceRequest("REQ010", "Jennifer Kim", "999 Aspen Blvd, Area B", ServiceType.Electricity, "Transformer malfunction", RequestPriority.Emergency),
                // Adding more sample requests to reach 20
                new ServiceRequest("REQ011", "David Wilson", "111 Oak Street, Area C", ServiceType.Water, "Water meter installation", RequestPriority.Medium),
                new ServiceRequest("REQ012", "Sarah Thompson", "222 Pine Avenue, Area D", ServiceType.Electricity, "Power line maintenance", RequestPriority.Low),
                new ServiceRequest("REQ013", "Michael Brown", "333 Elm Road, Area A", ServiceType.Waste, "Recycling bin replacement", RequestPriority.Low),
                new ServiceRequest("REQ014", "Emily Davis", "444 Maple Lane, Area B", ServiceType.Road, "Speed bump installation", RequestPriority.Medium),
                new ServiceRequest("REQ015", "Christopher Lee", "555 Birch Drive, Area C", ServiceType.Sanitation, "Public restroom cleaning", RequestPriority.High),
                new ServiceRequest("REQ016", "Amanda White", "666 Cedar Court, Area D", ServiceType.Water, "Water quality testing", RequestPriority.Medium),
                new ServiceRequest("REQ017", "Daniel Harris", "777 Spruce Way, Area A", ServiceType.Electricity, "Electrical panel upgrade", RequestPriority.High),
                new ServiceRequest("REQ018", "Jessica Martin", "888 Willow Circle, Area B", ServiceType.Waste, "Hazardous waste pickup", RequestPriority.Emergency),
                new ServiceRequest("REQ019", "Kevin Anderson", "999 Aspen Terrace, Area C", ServiceType.Road, "Road resurfacing", RequestPriority.Medium),
                new ServiceRequest("REQ020", "Michelle Clark", "1010 Oak Boulevard, Area D", ServiceType.Sanitation, "Sewer line inspection", RequestPriority.High)
            };

            // Set varied statuses and teams
            var random = new Random();
            string[] teams = { "Water Team A", "Electric Crew B", "Sanitation Unit", "Road Repair Team", "Emergency Response" };
            RequestStatus[] statuses = { RequestStatus.Pending, RequestStatus.InProgress, RequestStatus.Completed, RequestStatus.Cancelled };

            foreach (var request in requests)
            {
                request.Status = statuses[random.Next(statuses.Length)];
                if (request.Status == RequestStatus.InProgress)
                    request.AssignedTeam = teams[random.Next(teams.Length)];
                if (request.Status == RequestStatus.Completed)
                    request.CompletionDate = DateTime.Now.AddDays(-random.Next(1, 30));

                // Add to all data structures
                bst.Insert(request);
                avlTree.Insert(request);
                rbTree.Insert(request);
                priorityQueue.Enqueue(request);
                allRequests.Add(request);
            }

            InitializeServiceAreas();
        }

        private void InitializeServiceAreas()
        {
            serviceGraph.AddConnection("Area A", "Area B", 8);
            serviceGraph.AddConnection("Area B", "Area C", 12);
            serviceGraph.AddConnection("Area A", "Area C", 15);
            serviceGraph.AddConnection("Area C", "Area D", 10);
            serviceGraph.AddConnection("Area B", "Area D", 18);
            serviceGraph.AddConnection("Area D", "Area E", 14);
            serviceGraph.AddConnection("Area C", "Area E", 22);
        }

        private void StyleForm()
        {
            // Styling is handled in individual component creation
        }

        private void DisplayAllRequests()
        {
            // Implementation for displaying requests in UI
        }

        // Enhanced demonstration methods with better UI
        private void ShowBSTTraversal()
        {
            var sortedRequests = bst.InOrderTraversal();
            string result = "🌳 BINARY SEARCH TREE TRAVERSAL\n";
            result += "═══════════════════════════════\n\n";
            result += "In-order traversal (sorted by Request ID):\n\n";

            int count = 0;
            foreach (var request in sortedRequests)
            {
                if (count++ >= 15) break; // Show first 15 for readability
                string statusIcon = GetStatusIcon(request.Status);
                string priorityIcon = GetPriorityIcon(request.Priority);
                result += $"{statusIcon} {priorityIcon} {request.RequestId}: {request.Type} - {request.Status}\n";
            }

            result += $"\n📈 Performance: O(log n) search, O(n) traversal";
            result += $"\n📊 Total requests in BST: {sortedRequests.Count}";
            ShowCustomMessageBox("BST Demonstration", result, PrimaryColor);
        }

        private void ShowAVLSearch()
        {
            // Search for multiple sample requests
            string result = "⚖️ AVL TREE SEARCH\n";
            result += "═══════════════════\n\n";
            result += "Searching for sample requests:\n\n";

            // Search for first 5 requests
            for (int i = 0; i < 5; i++)
            {
                var request = allRequests[i];
                var avlResult = avlTree.Search(request.RequestId);
                string statusIcon = GetStatusIcon(request.Status);
                result += $"{statusIcon} {request.RequestId}: {(avlResult != null ? "✅ FOUND" : "❌ NOT FOUND")}\n";
            }

            result += "\n🔄 Self-balancing properties:\n";
            result += "• Automatic rotations maintain balance\n";
            result += "• Guaranteed O(log n) performance\n";
            result += "• Perfect for frequently updated data\n";
            result += "• Height difference ≤ 1 between subtrees";

            ShowCustomMessageBox("AVL Tree Search", result, SecondaryColor);
        }

        private void ShowRedBlackTree()
        {
            string result = "🔴 RED-BLACK TREE\n";
            result += "══════════════════\n\n";
            result += "Color-based balancing algorithm:\n\n";
            result += "🎨 Node Coloring Rules:\n";
            result += "• Root is always BLACK\n";
            result += "• RED nodes cannot have RED children\n";
            result += "• Every path has same BLACK nodes count\n\n";

            result += "📋 Sample Requests in Red-Black Tree:\n";
            for (int i = 0; i < 5; i++)
            {
                var request = allRequests[i + 5]; // Different set
                var rbResult = rbTree.Search(request.RequestId);
                string priorityIcon = GetPriorityIcon(request.Priority);
                result += $"{priorityIcon} {request.RequestId}: {request.Type}\n";
            }

            ShowCustomMessageBox("Red-Black Tree", result, AccentColor);
        }

        private void ShowBasicTree()
        {
            var allData = serviceTree.GetAllData();

            string result = "📊 BASIC TREE STRUCTURE\n";
            result += "═══════════════════════\n\n";
            result += "Municipal Services Hierarchy:\n\n";
            result += "🏢 Municipal Services\n";
            result += "├── 💧 Water Services\n";
            result += "├── ⚡ Electricity Services\n";
            result += "├── 🗑️ Waste Management\n";
            result += "├── 🛣️ Road Maintenance\n";
            result += "└── 🧹 Sanitation Services\n\n";
            result += "Total service categories: " + allData.Count;
            result += "\n\n🌐 Used for organizational hierarchy";

            ShowCustomMessageBox("Basic Tree Structure", result, SuccessColor);
        }

        private void ShowPriorityQueue()
        {
            string result = "🎯 PRIORITY QUEUE (MIN-HEAP)\n";
            result += "═══════════════════════════\n\n";
            result += "Processing order (Highest priority first):\n\n";

            var tempQueue = new PriorityQueue();
            foreach (var request in allRequests)
            {
                tempQueue.Enqueue(request);
            }

            int position = 1;
            int displayCount = 0;
            while (tempQueue.Count > 0 && displayCount < 10)
            {
                var request = tempQueue.Dequeue();
                string priorityIcon = GetPriorityIcon(request.Priority);
                string statusIcon = GetStatusIcon(request.Status);
                result += $"{position++}. {priorityIcon} {request.Priority,-9} {statusIcon} {request.RequestId}: {request.Type}\n";
                displayCount++;
            }

            result += $"\n⚡ Efficiency: O(log n) enqueue/dequeue operations";
            result += $"\n📊 Total in queue: {allRequests.Count}";
            ShowCustomMessageBox("Priority Queue", result, WarningColor);
        }

        private void ShowServiceAreas()
        {
            string result = "🗺️ SERVICE AREA GRAPH\n";
            result += "══════════════════════\n\n";

            result += "🔍 BFS Traversal from Area A:\n";
            var bfsResult = serviceGraph.BFS("Area A");
            result += "📍 " + string.Join(" → ", bfsResult) + "\n\n";

            result += "🌉 MINIMUM SPANNING TREE (Optimal Routes):\n";
            var mst = serviceGraph.GetMinimumSpanningTree();
            int totalDistance = 0;

            foreach (var edge in mst)
            {
                result += $"🛣️  {edge.from} ───{edge.distance}km───> {edge.to}\n";
                totalDistance += edge.distance;
            }

            result += $"\n📏 Total Optimal Network: {totalDistance}km";
            result += $"\n💰 Estimated fuel savings: {totalDistance * 0.3:F1} liters/day";

            ShowCustomMessageBox("Service Area Analysis", result, DarkBlue);
        }

        private string GetStatusIcon(RequestStatus status)
        {
            switch (status)
            {
                case RequestStatus.Pending:
                    return "⏳";
                case RequestStatus.InProgress:
                    return "🔄";
                case RequestStatus.Completed:
                    return "✅";
                case RequestStatus.Cancelled:
                    return "❌";
                default:
                    return "📄";
            }
        }

        private string GetPriorityIcon(RequestPriority priority)
        {
            switch (priority)
            {
                case RequestPriority.Emergency:
                    return "🚨";
                case RequestPriority.High:
                    return "⚠️";
                case RequestPriority.Medium:
                    return "📋";
                case RequestPriority.Low:
                    return "💤";
                default:
                    return "📄";
            }
        }

        private void ShowCustomMessageBox(string title, string message, Color color)
        {
            Form messageBox = new Form()
            {
                Text = title,
                Size = new Size(600, 500), // Larger for better readability
                StartPosition = FormStartPosition.CenterParent,
                BackColor = LightBg,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Panel headerPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = color
            };

            Label titleLabel = new Label()
            {
                Text = title,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            TextBox contentBox = new TextBox()
            {
                Text = message,
                Multiline = true,
                ReadOnly = true,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = LightBg,
                ForeColor = DarkBlue,
                Font = new Font("Consolas", 10),
                ScrollBars = ScrollBars.Vertical,
                Margin = new Padding(20)
            };

            Button closeBtn = CreateStyledButton("Close", 250, 420, 100, 35, color);
            closeBtn.Click += (s, e) => messageBox.Close();

            headerPanel.Controls.Add(titleLabel);
            messageBox.Controls.AddRange(new Control[] { headerPanel, contentBox, closeBtn });
            messageBox.ShowDialog();
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            // FIXED: Enhanced search implementation
            string searchId = searchBox.Text.Trim().ToUpper();

            // Remove placeholder text if still present
            if (searchId == "ENTER REQUEST ID (E.G., REQ001)...")
            {
                ShowCustomMessageBox("Search Error", "Please enter a Request ID to search for.", AccentColor);
                return;
            }

            if (string.IsNullOrEmpty(searchId) || searchId == "ENTER REQUEST ID (E.G., REQ001)...")
            {
                ShowCustomMessageBox("Search Error", "Please enter a Request ID to search for.", AccentColor);
                return;
            }

            // Search using multiple data structures
            var bstResult = bst.Search(searchId);
            var avlResult = avlTree.Search(searchId);
            var rbResult = rbTree.Search(searchId);

            ServiceRequest result = bstResult ?? avlResult ?? rbResult;

            if (result != null)
            {
                string details = $"🔍 SEARCH RESULTS - {searchId}\n";
                details += "══════════════════════════\n\n";
                details += $"👤 Resident: {result.ResidentName}\n";
                details += $"🏠 Address: {result.Address}\n";
                details += $"🔧 Service: {result.Type}\n";
                details += $"📝 Description: {result.Description}\n";
                details += $"📊 Status: {GetStatusIcon(result.Status)} {result.Status}\n";
                details += $"🚨 Priority: {GetPriorityIcon(result.Priority)} {result.Priority}\n";
                details += $"📅 Submitted: {result.SubmitDate:yyyy-MM-dd}\n";
                if (!string.IsNullOrEmpty(result.AssignedTeam))
                    details += $"👥 Team: {result.AssignedTeam}\n";
                if (result.CompletionDate.HasValue)
                    details += $"✅ Completed: {result.CompletionDate.Value:yyyy-MM-dd}\n";

                details += $"\n🔍 Found in: ";
                List<string> foundIn = new List<string>();
                if (bstResult != null) foundIn.Add("BST");
                if (avlResult != null) foundIn.Add("AVL");
                if (rbResult != null) foundIn.Add("Red-Black");
                details += string.Join(", ", foundIn);

                ShowCustomMessageBox("Request Found", details, SuccessColor);
            }
            else
            {
                // Show available request IDs for user reference
                string availableIds = "Available Request IDs:\n";
                for (int i = 0; i < Math.Min(10, allRequests.Count); i++)
                {
                    availableIds += $"• {allRequests[i].RequestId}\n";
                }

                string errorMessage = $"No service request found with ID: {searchId}\n\n";
                errorMessage += availableIds;
                errorMessage += $"\nTry: REQ001, REQ002, REQ003, etc.";

                ShowCustomMessageBox("Not Found", errorMessage, AccentColor);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            // Add subtle animated background elements
            using (var brush = new SolidBrush(Color.FromArgb(5, 0, 139, 139)))
            {
                for (int i = 0; i < 10; i++)
                {
                    int x = (animationOffset + i * 100) % (this.Width + 200) - 100;
                    e.Graphics.FillEllipse(brush, x, 150, 80, 80);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animationTimer?.Stop();
                animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}