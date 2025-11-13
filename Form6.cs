using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace finalviolation
{
    public partial class Form6 : Form
    {
        private Label lblTitle, lblUsername, lblPassword, lblRole;
        private TextBox txtUsername, txtPassword;
        private ComboBox cmbRole;
        private Button btnRegister, btnBack;
        private Label lblMessage;

        // Set your static admin key here
        private const string AdminKey = "ADMIN123";

        public Form6()
        {
            // Form settings
            this.Text = "Register - Violation Management";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            InitializeComponents();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // This runs when Form5 loads
            // You can leave it empty if you don’t need it
        }

        private void InitializeComponents()
        {
            // Title
            lblTitle = new Label()
            {
                Text = "Create a New Account",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(90, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // Username
            lblUsername = new Label()
            {
                Text = "Username:",
                Location = new Point(50, 70),
                AutoSize = true
            };
            this.Controls.Add(lblUsername);

            txtUsername = new TextBox()
            {
                Location = new Point(150, 65),
                Width = 220
            };
            this.Controls.Add(txtUsername);

            // Password
            lblPassword = new Label()
            {
                Text = "Password:",
                Location = new Point(50, 110),
                AutoSize = true
            };
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox()
            {
                Location = new Point(150, 105),
                Width = 220,
                PasswordChar = '*'
            };
            this.Controls.Add(txtPassword);

            // Role
            lblRole = new Label()
            {
                Text = "Role:",
                Location = new Point(50, 150),
                AutoSize = true
            };
            this.Controls.Add(lblRole);

            cmbRole = new ComboBox()
            {
                Location = new Point(150, 145),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Staff");
            this.Controls.Add(cmbRole);

            // Register Button
            btnRegister = new Button()
            {
                Text = "Register",
                Location = new Point(150, 190),
                Size = new Size(100, 30),
                BackColor = Color.LightGreen
            };
            btnRegister.Click += BtnRegister_Click;
            this.Controls.Add(btnRegister);

            // Back Button
            btnBack = new Button()
            {
                Text = "Back",
                Location = new Point(270, 190),
                Size = new Size(100, 30),
                BackColor = Color.LightGray
            };
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            // Message Label
            lblMessage = new Label()
            {
                Text = "",
                Location = new Point(50, 240),
                AutoSize = true,
                ForeColor = Color.Red
            };
            this.Controls.Add(lblMessage);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                lblMessage.Text = "Please fill in all fields.";
                return;
            }

            // If role is Admin, require static key
            if (role == "Admin")
            {
                string inputKey = InputDialog.Show("Admin Key Required", "Enter Admin Registration Key:");
                if (inputKey != AdminKey)
                {
                    MessageBox.Show("Incorrect Admin Key! You cannot register as Admin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using (MySqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO users (username, password, role) VALUES (@username, @password, @role)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password); // You can hash this later
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Go back to login
                    Form5 loginForm = new Form5();
                    loginForm.Show();
                    this.Hide();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) // Duplicate username
                    lblMessage.Text = "Username already exists!";
                else
                    lblMessage.Text = "Error: " + ex.Message;
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Form5 loginForm = new Form5();
            loginForm.Show();
            this.Hide();
        }
    }

    // Custom input dialog for admin key
    public static class InputDialog
    {
        public static string Show(string title, string prompt)
        {
            Form promptForm = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterScreen
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = prompt, AutoSize = true };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 340, PasswordChar = '*' };
            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 80, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { promptForm.Close(); };

            promptForm.Controls.Add(textLabel);
            promptForm.Controls.Add(inputBox);
            promptForm.Controls.Add(confirmation);
            promptForm.AcceptButton = confirmation;

            return promptForm.ShowDialog() == DialogResult.OK ? inputBox.Text : "";
        }
    }
}
