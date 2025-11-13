using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace finalviolation
{
    public partial class Form3 : Form
    {
        private DataGridView dgvRanking;

        public string UserRole { get; set; } = ""; // default
        public Form3()
        {
            InitializeComponent();
            Load += Form3_Load;
            cmbCategory.Items.Add("Test Item");
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Show Dashboard button only for Admin
            if (UserRole != null && UserRole.Equals("Staff", StringComparison.OrdinalIgnoreCase))
            {
                button1.Visible = false; // hide for Staff
                button2.Visible = false;
                button3.Visible = false;
            }
            else
            {
                button1.Visible = true; // show for Admin
                button2.Visible = true;
            }

            InitializeComboBoxes();
            CreateRankingPanel(ranking);


            // ✅ Initialize combo boxes
            InitializeComboBoxes();

            // Default selections
            cmbStatus.SelectedItem = "Pending";
            dtpDate.Value = DateTime.Today;

            // Load ranking panel
            CreateRankingPanel(ranking);
        }

        private void InitializeComboBoxes()
        {
            // 🔹 Violation Categories
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new string[]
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
            });

            // 🔹 Severity Levels
            cmbSeverity.Items.Clear();
            cmbSeverity.Items.AddRange(new string[]
            {
                "Minor",
                "Moderate",
                "Major",
                "Severe"
            });

            // 🔹 Status Options
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[]
            {
                "Pending",
                "Under Investigation",
                "Resolved",
                "Dismissed"
            });
        }

        // ✅ Submit button – Save to MySQL database
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            
        }

        // ✅ Clear all fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtStudentName.Clear();
            txtStudentID.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbSeverity.SelectedIndex = -1;
            txtDescription.Clear();
            txtReportedBy.Clear();
            cmbStatus.SelectedIndex = 0;
            txtActionTaken.Clear();
            dtpDate.Value = DateTime.Today;
        }

        // ✅ Navigation Buttons (Fixed)
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.UserRole = this.UserRole;
            form.Show();
            this.Hide();
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text) ||
                string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                cmbCategory.SelectedIndex == -1 ||
                cmbSeverity.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtDescription.Text) ||
                string.IsNullOrWhiteSpace(txtReportedBy.Text))
            {
                MessageBox.Show("Please fill out all required fields (*) before submitting.",
                                "Missing Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.InsertViolation(
                    txtStudentName.Text,
                    txtStudentID.Text,
                    cmbCategory.SelectedItem.ToString(),
                    cmbSeverity.SelectedItem.ToString(),
                    dtpDate.Value,
                    cmbStatus.SelectedItem?.ToString() ?? "Pending",
                    txtDescription.Text,
                    txtReportedBy.Text,
                    txtActionTaken.Text
                );

                MessageBox.Show("✅ Violation successfully saved to MySQL database!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();

                // 🔹 Refresh the ranking panel automatically
                CreateRankingPanel(ranking);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateRankingPanel(Panel targetPanel)
        {
            targetPanel.Controls.Clear();

            // Enable scrolling
            targetPanel.AutoScroll = true;

            Label title = new Label()
            {
                Text = "🏆 Violator Ranking",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            targetPanel.Controls.Add(title);

            Label subtitle = new Label()
            {
                Text = "Ranking of students based on severity points",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DimGray,
                Location = new Point(20, 45),
                AutoSize = true
            };
            targetPanel.Controls.Add(subtitle);

            // Fetch ranking data from database (limit top 15)
            DataTable dt = DatabaseHelper.GetDataTable(@"
        SELECT 
            student_name,
            student_id,
            SUM(
                CASE severity
                    WHEN 'Minor' THEN 1
                    WHEN 'Moderate' THEN 2
                    WHEN 'Major' THEN 3
                    WHEN 'Severe' THEN 4
                    ELSE 0
                END
            ) AS severity_points,
            COUNT(*) AS total_violations
        FROM violations
        GROUP BY student_name, student_id
        ORDER BY severity_points DESC, total_violations DESC
        LIMIT 15
    ");

            int startY = 80;
            int rank = 1;

            foreach (DataRow row in dt.Rows)
            {
                AddRankingCard(targetPanel,
                    rank,
                    row["student_name"].ToString(),
                    Convert.ToInt32(row["severity_points"]),
                    Convert.ToInt32(row["total_violations"]),
                    20,
                    startY
                );
                startY += 90; // spacing between cards
                rank++;
            }
        }


        private void AddRankingCard(Panel parent, int rank, string name, int points, int totalViolations, int x, int y)
        {
            Panel card = new Panel()
            {
                Size = new Size(510, 90),
                Location = new Point(x, y),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Ranking badge
            Label lblRank = new Label()
            {
                Text = $"#{rank}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(50, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(5, 10),
                BackColor = rank == 1 ? Color.Gold :
                            rank == 2 ? Color.Silver :
                            rank == 3 ? Color.Peru : Color.LightGray,
                ForeColor = Color.Black
            };
            card.Controls.Add(lblRank);

            // Student name
            Label lblName = new Label()
            {
                Text = name,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(70, 10),
                AutoSize = true
            };
            card.Controls.Add(lblName);

            // Points badge
            Label lblPoints = new Label()
            {
                Text = $"Points: {points}",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.LightSkyBlue,
                ForeColor = Color.Black,
                Location = new Point(70, 35),
                AutoSize = true,
                Padding = new Padding(5, 2, 5, 2)
            };
            card.Controls.Add(lblPoints);

            // Total violations
            Label lblViolations = new Label()
            {
                Text = $"Violations: {totalViolations}",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(180, 35),
                AutoSize = true
            };
            card.Controls.Add(lblViolations);

            // Modern Custom Progress Bar
            Panel progressBackground = new Panel()
            {
                Location = new Point(70, 60),
                Size = new Size(400, 15),
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(progressBackground);

            // Foreground bar
            Panel progressForeground = new Panel()
            {
                Location = new Point(0, 0),
                Size = new Size((int)(400 * ((double)points / GetMaxPoints())), 15),
                BackColor = GetRankColor(rank) // modern gradient-like color
            };
            progressBackground.Controls.Add(progressForeground);

            parent.Controls.Add(card);
        }

        private Color GetRankColor(int rank)
        {
            if (rank == 1)
                return Color.FromArgb(255, 215, 0); // Gold
            else if (rank == 2)
                return Color.FromArgb(192, 192, 192); // Silver
            else if (rank == 3)
                return Color.FromArgb(205, 127, 50); // Bronze
            else
                return Color.FromArgb(52, 152, 219); // Blue for others
        }

        private int GetMaxPoints()
        {
            DataTable dt = DatabaseHelper.GetDataTable(@"
        SELECT 
            SUM(
                CASE severity
                    WHEN 'Minor' THEN 1
                    WHEN 'Moderate' THEN 2
                    WHEN 'Major' THEN 3
                    WHEN 'Severe' THEN 4
                    ELSE 0
                END
            ) AS max_points
        FROM violations
        GROUP BY student_name, student_id
        ORDER BY max_points DESC
        LIMIT 1
    ");

            if (dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0]["max_points"]);
            return 1; // avoid zero
        }



        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ranking_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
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
