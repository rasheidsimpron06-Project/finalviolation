using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace finalviolation
{
    public partial class Form5 : Form
    {
        private Label lblTitle, lblUsername, lblPassword;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnRegister;
        private Label lblMessage;

        public Form5()
        {
            // Form settings
            this.Text = "Login - Violation Management";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            InitializeComponents();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // This runs when Form5 loads
            // You can leave it empty if you don’t need it
        }

        private void InitializeComponents()
        {
            // Title
            lblTitle = new Label()
            {
                Text = "Violation Management Login",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(50, 20),
                AutoSize = true,
                ForeColor = Color.FromArgb(33, 150, 243) // Modern blue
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
                Width = 180,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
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
                Width = 180,
                Font = new Font("Segoe UI", 10),
                PasswordChar = '*',
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtPassword);

            // Login Button
            btnLogin = new Button()
            {
                Text = "Login",
                Location = new Point(50, 150),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);

            // Register Button
            btnRegister = new Button()
            {
                Text = "Register",
                Location = new Point(210, 150),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;
            this.Controls.Add(btnRegister);

            // Message Label
            lblMessage = new Label()
            {
                Text = "",
                Location = new Point(50, 200),
                AutoSize = true,
                ForeColor = Color.Red
            };
            this.Controls.Add(lblMessage);

            // Hover Effects
            btnLogin.MouseEnter += (s, e) => { btnLogin.BackColor = Color.FromArgb(30, 136, 229); };
            btnLogin.MouseLeave += (s, e) => { btnLogin.BackColor = Color.FromArgb(33, 150, 243); };

            btnRegister.MouseEnter += (s, e) => { btnRegister.BackColor = Color.FromArgb(67, 160, 71); };
            btnRegister.MouseLeave += (s, e) => { btnRegister.BackColor = Color.FromArgb(76, 175, 80); };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Enter username and password.";
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT role FROM users WHERE username=@username AND password=@password";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password); // For production, hash passwords!

                    object roleObj = cmd.ExecuteScalar();

                    if (roleObj != null)
                    {
                        string role = roleObj.ToString();

                        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        {
                            Form1 dashboard = new Form1();
                            dashboard.Show();
                            this.Hide();
                        }
                        else if (role.Equals("Staff", StringComparison.OrdinalIgnoreCase))
                        {
                            Form3 staffForm = new Form3();
                            staffForm.UserRole = role;
                            staffForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            lblMessage.Text = "Invalid role assigned.";
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Incorrect username or password.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            Form6 registerForm = new Form6(); // Open the Register Form
            registerForm.Show();
            this.Hide();
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form5());
        }
    }
}
