using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace finalviolation
{
    public partial class Form2 : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;
        private DataTable violationsTable;
        private Label lblDetails;
        private ComboBox cmbStatus;
        private Button btnSaveStatus;
        private Button btnPrintSelected;
        private int currentViolationId = -1;

        private readonly string[] StatusOptions = { "Pending", "Under Investigation", "Resolved", "Dismissed" };

        private Label lblLoading;

        public string UserRole { get; set; } = ""; // default
        public Form2()
        {
            InitializeComponent();
            Load += Form2_Load;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Show Dashboard button only for Admin
            if (UserRole != null && UserRole.Equals("Staff", StringComparison.OrdinalIgnoreCase))
            {
                button1.Visible = false; // hide for Staff
                button2.Visible = false;
            }
            else
            {
                button1.Visible = true; // show for Admin
                button2.Visible = true;
            }

            CreateViolationRecordsTable(panelViolationRecords);
            InitializeDetailsPanel(panel1);
        }

        private void CreateViolationRecordsTable(Panel targetPanel)
        {
            targetPanel.Controls.Clear();

            Label title = new Label()
            {
                Text = "📋 Violation Records",
                Font = new Font("Segoe UI Semibold", 14),
                Location = new Point(20, 20),
                AutoSize = true
            };
            targetPanel.Controls.Add(title);

            txtSearch = new TextBox()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 60),
                Size = new Size(300, 28),
                Text = "Search by name, ID, category, severity, or status...",
                ForeColor = Color.Gray
            };
            targetPanel.Controls.Add(txtSearch);

            txtSearch.Enter += (s, e) =>
            {
                if (txtSearch.Text == "Search by name, ID, category, severity, or status...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };
            txtSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Search by name, ID, category, severity, or status...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };
            txtSearch.TextChanged += (s, e) => ApplySearchFilter();

            dgv = new DataGridView()
            {
                Location = new Point(20, 110),
                Size = new Size(900, 350),
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            };
            dgv.CellFormatting += Dgv_CellFormatting;
            dgv.CellClick += Dgv_CellClick;
            targetPanel.Controls.Add(dgv);

            LoadViolationData();
        }

        private void InitializeDetailsPanel(Panel targetPanel)
        {
            targetPanel.Controls.Clear();

            Label title = new Label()
            {
                Text = "👁️ Violation Details Viewer",
                Font = new Font("Segoe UI Semibold", 14),
                Location = new Point(20, 20),
                AutoSize = true
            };
            targetPanel.Controls.Add(title);

            lblDetails = new Label()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 60),
                AutoSize = false,
                Size = new Size(targetPanel.Width - 40, targetPanel.Height - 200),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            targetPanel.Controls.Add(lblDetails);

            // ComboBox for editable status
            cmbStatus = new ComboBox()
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, targetPanel.Height - 120),
                Size = new Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            cmbStatus.Items.AddRange(StatusOptions);
            targetPanel.Controls.Add(cmbStatus);

            lblLoading = new Label()
            {
                Text = "⏳ Generating report, please wait...",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                AutoSize = true,
                Location = new Point(20, panel1.Height - 60),
                Visible = false, // hide by default
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            panel1.Controls.Add(lblLoading);

            // Save button for status
            btnSaveStatus = new Button()
            {
                Text = "💾 Save Changes",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(230, targetPanel.Height - 120),
                Size = new Size(140, 30),
                BackColor = Color.LightGreen,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnSaveStatus.Click += BtnSaveStatus_Click;
            targetPanel.Controls.Add(btnSaveStatus);

            // Print button BELOW ComboBox
            btnPrintSelected = new Button()
            {
                Text = "🖨️ Print Record",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(160, 35),
                BackColor = Color.LightSteelBlue,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            // Position directly under ComboBox
            btnPrintSelected.Location = new Point(cmbStatus.Left, cmbStatus.Bottom + 10);

            btnPrintSelected.Click += BtnPrintSelected_Click;
            targetPanel.Controls.Add(btnPrintSelected);
        }

        private void LoadViolationData()
        {
            try
            {
                violationsTable = DatabaseHelper.GetViolations();
                dgv.DataSource = violationsTable;

                if (dgv.Columns.Contains("id"))
                    dgv.Columns["id"].Visible = false;

                // View Button
                if (!dgv.Columns.Contains("View"))
                {
                    int statusIndex = dgv.Columns["action_taken"].Index;
                    DataGridViewButtonColumn btnView = new DataGridViewButtonColumn()
                    {
                        Name = "View",
                        HeaderText = "View",
                        Text = "🔍 View",
                        UseColumnTextForButtonValue = true,
                        Width = 70
                    };
                    dgv.Columns.Insert(statusIndex + 1, btnView);
                }

               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading records: " + ex.Message);
            }
        }

        private void ApplySearchFilter()
        {
            if (violationsTable == null) return;

            string filter = txtSearch.Text.Trim();
            if (filter == "Search by name, ID, category, severity, or status...") filter = "";

            if (string.IsNullOrEmpty(filter))
            {
                dgv.DataSource = violationsTable;
            }
            else
            {
                DataView dv = new DataView(violationsTable);

                // 🔹 Filter by multiple columns: student_name, student_id, category, severity, status
                dv.RowFilter =
                    $"student_name LIKE '%{filter}%' OR " +
                    $"student_id LIKE '%{filter}%' OR " +
                    $"category LIKE '%{filter}%' OR " +
                    $"severity LIKE '%{filter}%' OR " +
                    $"status LIKE '%{filter}%'";

                dgv.DataSource = dv;
            }
        }


        private void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].Name == "severity" && e.Value != null)
            {
                string severity = e.Value.ToString();
                switch (severity)
                {
                    case "Minor": e.CellStyle.BackColor = Color.LightGray; break;
                    case "Moderate": e.CellStyle.BackColor = Color.Gold; break;
                    case "Major": e.CellStyle.BackColor = Color.Orange; break;
                    case "Severe": e.CellStyle.BackColor = Color.IndianRed; break;
                }
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgv.Columns[e.ColumnIndex].Name == "View")
            {
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
                ShowViolationDetails(id);
            }
            else if (dgv.Columns[e.ColumnIndex].Name == "Print")
            {
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
                PrintRecord(id);
            }
        }

        public void ShowViolationDetails(int id)
        {
            DataRow row = violationsTable.AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["id"]) == id);
            if (row == null) return;

            currentViolationId = id;

            lblDetails.Text =
                $"🧍 Name: {row["student_name"]}\n" +
                $"🎓 Student ID: {row["student_id"]}\n" +
                $"🏷️ Category: {row["category"]}\n" +
                $"⚠️ Severity: {row["severity"]}\n" +
                $"📅 Date: {row["violation_date"]}\n" +
                $"👮 Reported By: {row["reported_by"]}\n" +
                $"📝 Action Taken: {row["action_taken"]}\n\n" +
                $"📖 Description:\n{row["description"]}\n\n" +
                $"📌 Status: {row["status"]}";

            cmbStatus.SelectedItem = row["status"].ToString();
        }

        private void BtnSaveStatus_Click(object sender, EventArgs e)
        {
            if (currentViolationId == -1)
            {
                MessageBox.Show("Select a record first!");
                return;
            }

            string newStatus = cmbStatus.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(newStatus))
            {
                MessageBox.Show("Please select a status!");
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE violations SET status = @status WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", currentViolationId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("✅ Status updated successfully!");
                LoadViolationData();
                ShowViolationDetails(currentViolationId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message);
            }
        }

        private async void BtnPrintSelected_Click(object sender, EventArgs e)
        {
            if (currentViolationId == -1)
            {
                MessageBox.Show("Please select a record first!");
                return;
            }

            try
            {
                lblLoading.Visible = true;
                btnPrintSelected.Enabled = false;

                // Prepare the DataTable in background
                DataTable dt = await System.Threading.Tasks.Task.Run(() => PrepareReportData(currentViolationId));

                // Now safely update CrystalReportViewer on UI thread
                Form4 frm4 = new Form4();
                CrystalReport2 report = new CrystalReport2();
                report.SetDataSource(dt);
                frm4.crystalReportViewer1.ReportSource = report;
                frm4.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing record: " + ex.Message);
            }
            finally
            {
                lblLoading.Visible = false;
                btnPrintSelected.Enabled = true;
            }
        }

        // Only prepare data in background
        private DataTable PrepareReportData(int id)
        {
            DataRow row = violationsTable.AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["id"]) == id);
            if (row == null) return null;

            DataTable dt = new DataTable("tbl_info");
            dt.Columns.Add("student_name", typeof(string));
            dt.Columns.Add("student_id", typeof(string));
            dt.Columns.Add("category", typeof(string));
            dt.Columns.Add("severity", typeof(string));
            dt.Columns.Add("violation_date", typeof(string));
            dt.Columns.Add("reported_by", typeof(string));
            dt.Columns.Add("action_taken", typeof(string));
            dt.Columns.Add("description", typeof(string));
            dt.Columns.Add("status", typeof(string));

            dt.Rows.Add(
                row["student_name"],
                row["student_id"],
                row["category"],
                row["severity"],
                row["violation_date"],
                row["reported_by"],
                row["action_taken"],
                row["description"],
                row["status"]
            );

            return dt;
        }

        private void PrintRecord(int id)
        {
            try
            {
                DataRow row = violationsTable.AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["id"]) == id);
                if (row == null) return;

                DataTable dt = new DataTable("tbl_info");
                dt.Columns.Add("student_name", typeof(string));
                dt.Columns.Add("student_id", typeof(string));
                dt.Columns.Add("category", typeof(string));
                dt.Columns.Add("severity", typeof(string));
                dt.Columns.Add("violation_date", typeof(string));
                dt.Columns.Add("reported_by", typeof(string));
                dt.Columns.Add("action_taken", typeof(string));
                dt.Columns.Add("description", typeof(string));
                dt.Columns.Add("status", typeof(string));

                dt.Rows.Add(
                    row["student_name"],
                    row["student_id"],
                    row["category"],
                    row["severity"],
                    row["violation_date"],
                    row["reported_by"],
                    row["action_taken"],
                    row["description"],
                    row["status"]
                );

                Form4 frm4 = new Form4();
                CrystalReport2 report = new CrystalReport2();
                report.SetDataSource(dt);
                frm4.crystalReportViewer1.ReportSource = report;
                frm4.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing record: " + ex.Message);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            form.UserRole = this.UserRole;
            form.Show();
            this.Hide();
        }

        private void savedata()
        {
            string connStr = "server=localhost;user=root;password=1234;database=violationdb;";
            string query = "SELECT * FROM violations";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connStr);
                    DataSet ds = new DataSet("violationdb");

                    adapter.Fill(ds, "violations");

                    ds.WriteXml("data.xml", XmlWriteMode.WriteSchema);
                    ds.WriteXmlSchema("data.xsd");

                    MessageBox.Show("XML and XSD files saved successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR: " + ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            savedata();
        }

        private void dgvViolations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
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
