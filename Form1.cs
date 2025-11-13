using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace finalviolation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDashboard(panelDashboard);
            CreateCategoryDashboard(panelCategories);
            CreateRecentViolations(panelRecentViolations);
            LoadDashboardCounts();
        }

        private void CreateDashboard(Panel targetPanel)
        {
            targetPanel.Controls.Clear();

            Label title = new Label()
            {
                Text = "Violation Severity Classification",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            targetPanel.Controls.Add(title);

            Label subtitle = new Label()
            {
                Text = "Distribution of violations by severity level",
                Font = new Font("Segoe UI", 9),
                Location = new Point(20, 45),
                AutoSize = true
            };
            targetPanel.Controls.Add(subtitle);

            // ✅ Fetch data from DB
            int minorCount = DatabaseHelper.GetCount("SELECT COUNT(*) FROM violations WHERE severity='Minor'");
            int majorCount = DatabaseHelper.GetCount("SELECT COUNT(*) FROM violations WHERE severity='Major'");
            int severeCount = DatabaseHelper.GetCount("SELECT COUNT(*) FROM violations WHERE severity='Severe'");
            int total = minorCount + majorCount + severeCount;

            // Progress Bars
            AddViolationRow(targetPanel, "Minor Violations", "Low-level infractions", Color.LightGreen, minorCount, total, 20, 80);
            AddViolationRow(targetPanel, "Major Violations", "Serious misconduct", Color.Gold, majorCount, total, 20, 130);
            AddViolationRow(targetPanel, "Severe Violations", "Critical incidents", Color.IndianRed, severeCount, total, 20, 180);
        }

        private void AddViolationRow(Panel parent, string title, string description, Color color, int value, int max, int x, int y)
        {
            Panel icon = new Panel()
            {
                Size = new Size(20, 20),
                Location = new Point(x, y + 5),
                BackColor = color,
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(icon);

            Label lblTitle = new Label()
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(x + 30, y),
                AutoSize = true
            };
            parent.Controls.Add(lblTitle);

            Label lblDesc = new Label()
            {
                Text = description,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(x + 30, y + 20),
                AutoSize = true
            };
            parent.Controls.Add(lblDesc);

            ProgressBar bar = new ProgressBar()
            {
                Location = new Point(400, y + 5),
                Size = new Size(200, 20),
                Maximum = (max == 0 ? 1 : max),
                Value = value
            };
            parent.Controls.Add(bar);

            Label lblValue = new Label()
            {
                Text = value.ToString(),
                Location = new Point(620, y + 5),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };
            parent.Controls.Add(lblValue);
        }

        private void CreateCategoryDashboard(Panel targetPanel)
        {
            targetPanel.Controls.Clear();

            Label title = new Label()
            {
                Text = "Violation Categories",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            targetPanel.Controls.Add(title);

            Label subtitle = new Label()
            {
                Text = "Breakdown by violation type",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                Location = new Point(20, 45),
                AutoSize = true
            };
            targetPanel.Controls.Add(subtitle);

            // ✅ Fetch dynamic data
            string[] categories =
             {
                "Uniform Violation",
                "Littering",
                "Cheating",
                "Cutting Classes",
                "Disrespect to Faculty",               
                "Bullying",
                "Vandalism",
                "Smoking",
                "Other"
             };
            int startY = 80;

            foreach (var category in categories)
            {
                int count = DatabaseHelper.GetCount($"SELECT COUNT(*) FROM violations WHERE category='{category}'");
                AddCategoryRow(targetPanel, category, count, 10, 20, startY);
                startY += 30;
            }
        }

        private void AddCategoryRow(Panel parent, string name, int value, int max, int x, int y)
        {
            Label lblName = new Label()
            {
                Text = name,
                Font = new Font("Segoe UI", 10),
                Location = new Point(x, y),
                AutoSize = true
            };
            parent.Controls.Add(lblName);

            ProgressBar bar = new ProgressBar()
            {
                Location = new Point(200, y + 3),
                Size = new Size(200, 15),
                Maximum = (max == 0 ? 1 : max),
                Value = Math.Min(value, max),
                ForeColor = Color.DodgerBlue
            };
            parent.Controls.Add(bar);

            Label lblValue = new Label()
            {
                Text = value.ToString(),
                Font = new Font("Segoe UI", 10),
                Location = new Point(420, y),
                AutoSize = true
            };
            parent.Controls.Add(lblValue);
        }

        private void CreateRecentViolations(Panel targetPanel)
        {
            targetPanel.Controls.Clear();
            targetPanel.AutoScroll = true; // enable scroll

            Label title = new Label()
            {
                Text = "Recent Violations",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            targetPanel.Controls.Add(title);

            Label subtitle = new Label()
            {
                Text = "Latest reported incidents",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                Location = new Point(20, 45),
                AutoSize = true
            };
            targetPanel.Controls.Add(subtitle);

            // ✅ Load all violations (no date limit)
            DataTable dt = DatabaseHelper.GetDataTable("SELECT * FROM violations ORDER BY violation_date DESC");

            int startY = 80;
            int cardWidth = targetPanel.Width - 40;

            foreach (DataRow row in dt.Rows)
            {
                int violationId = Convert.ToInt32(row["id"]);

                AddViolationCard(
                    targetPanel,
                    violationId,
                    row["student_name"].ToString(),
                    row["severity"].ToString(),
                    row["description"].ToString(),
                    row["category"].ToString(),
                    Convert.ToDateTime(row["violation_date"]).ToString("yyyy-MM-dd"),
                    20,
                    startY,
                    cardWidth
                );

                startY += 90; // spacing between cards
            }
        }


        private void AddViolationCard(Panel parent, int violationId, string name, string severity, string description, string category, string date, int x, int y, int width)
        {
            Panel card = new Panel()
            {
                Size = new Size(width, 80),
                Location = new Point(x, y),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };

            // Hover effects
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(230, 240, 250);
                card.BorderStyle = BorderStyle.Fixed3D;
            };
            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;
            };

            // Click action: Show MessageBox then open Form2 with details
            card.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show($"View details for {name}?", "Violation Clicked", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (result == DialogResult.Yes)
                {
                    Form2 form2 = new Form2();
                    form2.Show();
                    this.Hide();

                    // Call method to display the violation details immediately
                    form2.ShowViolationDetails(violationId);
                }
            };

            Label lblName = new Label()
            {
                Text = name,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(10, 8),
                AutoSize = true
            };
            card.Controls.Add(lblName);

            Label lblSeverity = new Label()
            {
                Text = severity,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = GetSeverityColor(severity),
                Location = new Point(120, 10),
                AutoSize = true,
                Padding = new Padding(5, 2, 5, 2)
            };
            card.Controls.Add(lblSeverity);

            Label lblDescription = new Label()
            {
                Text = description,
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 35),
                AutoSize = true,
                MaximumSize = new Size(width - 20, 0)
            };
            card.Controls.Add(lblDescription);

            Label lblCategory = new Label()
            {
                Text = $"{category} • {date}",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(10, 55),
                AutoSize = true
            };
            card.Controls.Add(lblCategory);

            parent.Controls.Add(card);
        }

        private void LoadDashboardCounts()
        {
            try
            {
                // Total Violations
                int totalViolations = DatabaseHelper.GetCount("SELECT COUNT(*) FROM violations");
                count1.Text = totalViolations.ToString();

                // Pending Review (status = 'Pending')
                int pendingCount = DatabaseHelper.GetCount("SELECT COUNT(*) FROM violations WHERE status = 'Pending'");
                count2.Text = pendingCount.ToString();

                // Resolved (status = 'Resolved')
                int resolvedCount = DatabaseHelper.GetCount("SELECT COUNT(*) FROM violations WHERE status = 'Resolved'");
                count3.Text = resolvedCount.ToString();

                // Severe Cases (severity = 'Severe')
                int severeCount = DatabaseHelper.GetCount("SELECT COUNT(*) FROM violations WHERE severity = 'Severe'");
                count4.Text = severeCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Error loading dashboard counts:\n" + ex.Message,
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
        private Color GetSeverityColor(string severity)
        {
            switch (severity.ToLower())
            {
                case "minor": return Color.Gray;
                case "major": return Color.Orange;
                case "severe": return Color.Red;
                default: return Color.DarkGray;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form1 = new Form3();
            form1.Show();
            this.Hide();
        }

        private void panelCategories_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void logout_Click(object sender, EventArgs e)
        {
            Form5 form1 = new Form5();
            form1.Show();
            this.Hide();
        }
    }
}
