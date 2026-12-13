using System;
using System.Windows.Forms;
using GymMembership.Models;
using GymMembership.Services;

namespace GymMembership.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object? sender, EventArgs e)
        {
            if (cmbGender.Items.Count > 0)
                cmbGender.SelectedIndex = 0;

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Today;
            UpdateFeeDisplay();
        }

        private void cmbCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateFeeDisplay();
        }

        /// <summary>
        /// Updates the dynamic fee display based on the selected workout category.
        /// </summary>
        private void UpdateFeeDisplay()
        {
            string category = GetSelectedCategory();
            decimal fee = GymApiService.GetFeeByCategory(category);
            lblFeeValue.Text = $"{fee:0} ETB";
        }

        private string GetSelectedCategory()
        {
            string raw = cmbCategory.SelectedItem?.ToString() ?? "Aerobics";

            if (raw.Contains("Machine", StringComparison.OrdinalIgnoreCase))
                return "Machine";

            if (raw.Contains("Dumbbell", StringComparison.OrdinalIgnoreCase))
                return "Dumbbell";

            return "Aerobics";
        }

        private async void btnRegister_Click(object? sender, EventArgs e)
        {
            string fullName = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // 1. Validation
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter the member's full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please enter a contact phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            // 2. Prepare member request
            string category = GetSelectedCategory();
            DateTime startDate = dtpStartDate.Value.Date;

            var request = new CreateMemberRequest
            {
                FullName = fullName,
                Phone = phone,
                Category = category,
                Gender = cmbGender.SelectedItem?.ToString() ?? "Male",
                Address = txtAddress.Text.Trim(),
                RegistrationDate = startDate
            };

            // 3. Save to API / SQL Server
            btnRegister.Enabled = false;
            try
            {
                var (success, error, newMember) = await GymApiService.CreateMemberAsync(request);
                if (!success || newMember == null)
                {
                    MessageBox.Show(error ?? "Unable to register member.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string memberCode = string.IsNullOrWhiteSpace(newMember.MemberCode) ? $"MEM-{100 + newMember.Id}" : newMember.MemberCode;

                // 4. Prompt user to view in Members list or continue registering
                DialogResult choice = MessageBox.Show(
                    $"Member registered and activated successfully!\n\n" +
                    $"• Member ID: {memberCode}\n" +
                    $"• Name: {newMember.FullName}\n" +
                    $"• Phone: {newMember.Phone}\n" +
                    $"• Category: {newMember.Category} ({newMember.MonthlyFee:0} ETB)\n" +
                    $"• Start Date: {newMember.RegistrationDate:dd MMM yyyy}\n" +
                    $"• Expiration Date: {newMember.ExpirationDate:dd MMM yyyy}\n" +
                    $"• Status: 🟢 Active\n\n" +
                    $"Would you like to open the Members list now to view the new record?",
                    "Registration Successful",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (choice == DialogResult.Yes)
                {
                    MainForm? main = this.FindForm() as MainForm ?? this.ParentForm as MainForm;
                    main?.LoadForm(new MembershipForm());
                }
                else
                {
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(GymApiService.FormatConnectionError(ex), "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRegister.Enabled = true;
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            if (cmbGender.Items.Count > 0)
                cmbGender.SelectedIndex = 0;

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Today;
            UpdateFeeDisplay();
            txtName.Focus();
        }
    }
}
