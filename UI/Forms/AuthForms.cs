using System;
using System.Drawing;
using System.Windows.Forms;
using GreenLife.BLL;
using GreenLife.Models;

namespace GreenLife.UI
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblTitle;
        private RadioButton rbAdmin;
        private RadioButton rbCustomer;
        private readonly AuthService _authService;

        public LoginForm()
        {
            _authService = new AuthService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "GreenLife - Login";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTitle = new Label { Text = "GreenLife Organic Store", Font = new Font("Arial", 16, FontStyle.Bold), Bounds = new Rectangle(50, 20, 300, 40), TextAlign = ContentAlignment.MiddleCenter };

            Label lblUser = new Label { Text = "Name / Email:", Bounds = new Rectangle(50, 80, 150, 20) };
            txtUsername = new TextBox { Bounds = new Rectangle(50, 100, 280, 25) };

            Label lblPass = new Label { Text = "Password:", Bounds = new Rectangle(50, 140, 150, 20) };
            txtPassword = new TextBox { Bounds = new Rectangle(50, 160, 280, 25), PasswordChar = '*' };

            rbAdmin = new RadioButton { Text = "Admin", Bounds = new Rectangle(70, 200, 100, 20) };
            rbCustomer = new RadioButton { Text = "Customer", Bounds = new Rectangle(200, 200, 100, 20), Checked = true };

            btnLogin = new Button { Text = "Login", Bounds = new Rectangle(50, 240, 130, 35) };
            btnLogin.Click += BtnLogin_Click;

            btnRegister = new Button { Text = "Register", Bounds = new Rectangle(200, 240, 130, 35) };
            btnRegister.Click += (s, e) => {
                var regForm = new RegisterForm();
                regForm.ShowDialog();
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(rbAdmin);
            this.Controls.Add(rbCustomer);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);

            ThemeManager.ApplyTheme(this);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter valid credentials.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (rbAdmin.Checked)
                {
                    var admin = _authService.AdminLogin(txtUsername.Text, txtPassword.Text);
                    if (admin != null)
                    {
                        var dashboard = new AdminDashboard();
                        this.Hide();
                        dashboard.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Admin Credentials.");
                    }
                }
                else
                {
                    var customer = _authService.CustomerLogin(txtUsername.Text, txtPassword.Text);
                    if (customer != null)
                    {
                        var dashboard = new CustomerDashboard(customer);
                        this.Hide();
                        dashboard.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Customer Credentials.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}");
            }
        }
    }

    public class RegisterForm : Form
    {
        private TextBox txtName, txtEmail, txtPhone, txtAddress, txtPassword;
        private Button btnRegister;
        private readonly AuthService _authService;

        public RegisterForm()
        {
            _authService = new AuthService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Register Customer";
            this.Size = new Size(350, 450);
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 20;
            this.Controls.Add(new Label { Text = "Name:", Bounds = new Rectangle(20, y, 100, 20) });
            txtName = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Email:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtEmail = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Phone:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtPhone = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Address:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtAddress = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25) };

            this.Controls.Add(new Label { Text = "Password:", Bounds = new Rectangle(20, y += 40, 100, 20) });
            txtPassword = new TextBox { Bounds = new Rectangle(20, y += 20, 280, 25), PasswordChar = '*' };

            btnRegister = new Button { Text = "Register", Bounds = new Rectangle(20, y += 50, 280, 35) };
            btnRegister.Click += BtnRegister_Click;
            this.Controls.Add(btnRegister);

            this.Controls.Add(txtName);
            this.Controls.Add(txtEmail);
            this.Controls.Add(txtPhone);
            this.Controls.Add(txtAddress);
            this.Controls.Add(txtPassword);

            ThemeManager.ApplyTheme(this);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Name, Email, and Password are required.");
                return;
            }

            try
            {
                _authService.RegisterCustomer(new Customer
                {
                    Name = txtName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Address = txtAddress.Text,
                    Password = txtPassword.Text
                });

                MessageBox.Show("Registration Successful! You can now login.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
