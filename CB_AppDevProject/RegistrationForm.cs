using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace TransportLogSystem
{
    public partial class RegistrationForm : Form
    {
        private string usersFilePath = Path.Combine(Application.StartupPath, "users.txt");

        private Label lblTitle;
        private Label lblEmail;
        private TextBox txtNewEmail;
        private Label lblPassword;
        private TextBox txtNewPassword;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Button btnRegister;
        private Button btnCancel;

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Initialize all components first
            this.lblTitle = new Label();
            this.lblEmail = new Label();
            this.txtNewEmail = new TextBox();
            this.lblPassword = new Label();
            this.txtNewPassword = new TextBox();
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblConfirmPassword = new Label();
            this.txtConfirmPassword = new TextBox();
            this.btnRegister = new Button();
            this.btnCancel = new Button();

            // Suspend layout for performance
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new Point(120, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(260, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Create New Account";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new Point(50, 80);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(55, 20);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email:";

            // txtNewEmail
            this.txtNewEmail.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.txtNewEmail.Location = new Point(180, 77);
            this.txtNewEmail.Name = "txtNewEmail";
            this.txtNewEmail.Size = new Size(250, 26);
            this.txtNewEmail.TabIndex = 2;

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.Location = new Point(50, 120);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(88, 20);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password:";

            // txtNewPassword
            this.txtNewPassword.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPassword.Location = new Point(180, 117);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '*';
            this.txtNewPassword.Size = new Size(250, 26);
            this.txtNewPassword.TabIndex = 4;

            // lblConfirmPassword
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmPassword.Location = new Point(50, 160);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new Size(124, 20);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Text = "Confirm Password:";

            // txtConfirmPassword
            this.txtConfirmPassword.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPassword.Location = new Point(180, 157);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '*';
            this.txtConfirmPassword.Size = new Size(250, 26);
            this.txtConfirmPassword.TabIndex = 6;

            // lblFullName
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.Location = new Point(50, 200);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new Size(90, 20);
            this.lblFullName.TabIndex = 7;
            this.lblFullName.Text = "Full Name:";

            // txtFullName
            this.txtFullName.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.txtFullName.Location = new Point(180, 197);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new Size(250, 26);
            this.txtFullName.TabIndex = 8;

            // btnRegister
            this.btnRegister.BackColor = Color.SteelBlue;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.Location = new Point(120, 250);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(120, 35);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new EventHandler(BtnRegister_Click);

            // btnCancel
            this.btnCancel.BackColor = Color.Gray;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(260, 250);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(120, 35);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new EventHandler(BtnCancel_Click);

            // RegistrationForm
            this.ClientSize = new Size(500, 320);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtNewEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtNewPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegistrationForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Create New Account";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string email = txtNewEmail.Text.Trim();
            string password = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please fill in all fields.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!email.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match. Please confirm your password.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if user already exists
            if (FindUser(email) != null)
            {
                MessageBox.Show("This email is already registered.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Add new user
            if (AddUser(email, password, fullName))
            {
                MessageBox.Show("Registration successful! You can now login with your new account.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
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
    }
}