using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace TransportLogSystem
{
    public partial class LoginForm : Form
    {
        private string usersFilePath = Path.Combine(Application.StartupPath, "users.txt");

        private Label lblHeading;
        private Label lblEmail;
        private Label lblPassword;
        private Button btnSave;
        private Button btnLogin;
        private Button btnSignUp;
        private TextBox txtEmail;
        private TextBox txtPassword;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            InitializeUsersFile();
        }

        private void InitializeComponent()
        {
            this.lblHeading = new Label();
            this.lblEmail = new Label();
            this.lblPassword = new Label();
            this.btnSave = new Button();
            this.btnLogin = new Button();
            this.btnSignUp = new Button();
            this.txtEmail = new TextBox();
            this.txtPassword = new TextBox();

            this.SuspendLayout();

            // lblHeading
            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = Color.Transparent;
            this.lblHeading.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = Color.White;
            this.lblHeading.Location = new Point(350, 40);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new Size(605, 36);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Transport and vehicle fleet log system";

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = Color.Transparent;
            this.lblEmail.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = Color.White;
            this.lblEmail.Location = new Point(350, 150);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(180, 25);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email Address :";

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = Color.Transparent;
            this.lblPassword.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = Color.White;
            this.lblPassword.Location = new Point(350, 200);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(130, 25);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Password :";

            // btnSave
            this.btnSave.BackColor = Color.SteelBlue;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(350, 250);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(200, 40);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save Password";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(btnSave_Click);

            // btnLogin
            this.btnLogin.BackColor = Color.ForestGreen;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(570, 250);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(200, 40);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new EventHandler(btnLogin_Click);

            // btnSignUp
            this.btnSignUp.BackColor = Color.Orange;
            this.btnSignUp.FlatStyle = FlatStyle.Flat;
            this.btnSignUp.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.btnSignUp.ForeColor = Color.White;
            this.btnSignUp.Location = new Point(460, 310);
            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Size = new Size(200, 40);
            this.btnSignUp.TabIndex = 8;
            this.btnSignUp.Text = "Sign up";
            this.btnSignUp.UseVisualStyleBackColor = false;
            this.btnSignUp.Click += new EventHandler(btnSignUp_Click);

            // txtEmail
            this.txtEmail.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new Point(550, 150);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(300, 27);
            this.txtEmail.TabIndex = 9;

            // txtPassword
            this.txtPassword.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new Point(550, 200);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new Size(300, 27);
            this.txtPassword.TabIndex = 10;

            // LoginForm
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(64, 64, 64);
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnSignUp);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblHeading);
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Code Busters Logistics";
            this.Load += new EventHandler(LoginForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void InitializeUsersFile()
        {
            if (!File.Exists(usersFilePath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(usersFilePath));
                AddUser("admin@transport.com", "admin123", "System Administrator");
            }
        }

        private bool AddUser(string email, string password, string fullName)
        {
            try
            {
                string userRecord = $"{email}|{password}|{fullName}";

                using (StreamWriter sw = File.AppendText(usersFilePath))
                {
                    sw.WriteLine(userRecord);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating user: {ex.Message}");
                return false;
            }
        }

        private string[] FindUser(string email)
        {
            try
            {
                if (!File.Exists(usersFilePath))
                    return null;

                string[] allUsers = File.ReadAllLines(usersFilePath);

                foreach (string user in allUsers)
                {
                    string[] userData = user.Split('|');
                    if (userData.Length >= 3 && userData[0].Equals(email, StringComparison.OrdinalIgnoreCase))
                    {
                        return userData;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading user data: {ex.Message}");
            }

            return null;
        }

        private bool ValidateUser(string email, string password)
        {
            string[] userData = FindUser(email);

            if (userData != null && userData.Length >= 3)
            {
                return userData[1] == password;
            }

            return false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string savePath = Path.Combine(Application.StartupPath, "saved_password.txt");
                File.WriteAllText(savePath, $"Email: {txtEmail.Text}, Password: {txtPassword.Text}");

                MessageBox.Show("Password saved successfully!", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving password: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidateUser(email, password))
            {
                MessageBox.Show("Login successful! Welcome to the Transport System.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Here you would open the main application form
                // MainForm mainForm = new MainForm();
                // mainForm.Show();
                // this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password. Please try again.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            RegistrationForm regForm = new RegistrationForm();
            if (regForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Registration successful! You can now login.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}