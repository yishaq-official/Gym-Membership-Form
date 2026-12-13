using System;
using System.Windows.Forms;
using GymMembership.Forms;
using GymMembership.Services;

namespace GymMembership
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        public void ResetForm()
        {
            txtPassword.Clear();
            txtUser.Clear();
            txtUser.Focus();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                var (success, error, admin) = await GymApiService.LoginAsync(username, password);
                if (success && admin != null)
                {
                    MessageBox.Show($"Login Successful! Welcome, {admin.FullName}.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MainForm mainWindow = new MainForm();
                    mainWindow.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show(error ?? "Invalid Username or Password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUser.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(GymApiService.FormatConnectionError(ex), "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
