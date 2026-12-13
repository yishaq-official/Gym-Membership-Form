using System;
using System.Drawing;
using System.Windows.Forms;
using GymMembership.Models;
using GymMembership.Services;

namespace GymMembership.Forms
{
    /// <summary>
    /// Modal dialog for editing an existing member's details and workout category.
    /// </summary>
    public class EditMemberForm : Form
    {
        private readonly MemberModel _member;

        private readonly TextBox _txtName = new();
        private readonly TextBox _txtPhone = new();
        private readonly ComboBox _cmbGender = new();
        private readonly TextBox _txtAddress = new();
        private readonly ComboBox _cmbCategory = new();
        private readonly Label _lblFeeValue = new();
        private readonly Button _btnSave = new();
        private readonly Button _btnCancel = new();

        public MemberModel? UpdatedMember { get; private set; }

        public EditMemberForm(MemberModel member)
        {
            _member = member;
            InitializeDialog();
            PopulateFields();
        }

        private void InitializeDialog()
        {
            string code = string.IsNullOrWhiteSpace(_member.MemberCode) ? $"MEM-{100 + _member.Id}" : _member.MemberCode;

            Text = $"Edit Member — {code}";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            ClientSize = new Size(440, 420);

            var lblHeader = new Label
            {
                Text = $"Edit Member Details ({code})",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(24, 18),
                AutoSize = true
            };

            int y = 60;
            var lblName = CreateFieldLabel("Full Name:", 24, y);
            _txtName.Font = new Font("Segoe UI", 9.5F);
            _txtName.Location = new Point(24, y + 20);
            _txtName.Size = new Size(390, 24);

            y += 60;
            var lblPhone = CreateFieldLabel("Phone Number:", 24, y);
            _txtPhone.Font = new Font("Segoe UI", 9.5F);
            _txtPhone.Location = new Point(24, y + 20);
            _txtPhone.Size = new Size(390, 24);

            y += 60;
            var lblGender = CreateFieldLabel("Gender:", 24, y);
            _cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbGender.Font = new Font("Segoe UI", 9.5F);
            _cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            _cmbGender.Location = new Point(24, y + 20);
            _cmbGender.Size = new Size(140, 25);

            var lblCategory = CreateFieldLabel("Membership Category:", 184, y);
            _cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCategory.Font = new Font("Segoe UI", 9.5F);
            _cmbCategory.Items.AddRange(new object[]
            {
                "Aerobics — 500 ETB / month",
                "Machine — 500 ETB / month",
                "Dumbbell — 400 ETB / month"
            });
            _cmbCategory.Location = new Point(184, y + 20);
            _cmbCategory.Size = new Size(230, 25);
            _cmbCategory.SelectedIndexChanged += (_, _) => UpdateFeePreview();

            y += 60;
            var lblAddress = CreateFieldLabel("Address:", 24, y);
            _txtAddress.Font = new Font("Segoe UI", 9.5F);
            _txtAddress.Location = new Point(24, y + 20);
            _txtAddress.Size = new Size(390, 24);

            y += 60;
            var panelFee = new Panel
            {
                BackColor = Color.FromArgb(240, 253, 244),
                Location = new Point(24, y),
                Size = new Size(390, 44)
            };
            var lblFeeTitle = new Label
            {
                Text = "Updated Monthly Fee:",
                Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 101, 52),
                Location = new Point(12, 13),
                AutoSize = true
            };
            _lblFeeValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _lblFeeValue.ForeColor = Color.FromArgb(22, 101, 52);
            _lblFeeValue.Location = new Point(290, 10);
            _lblFeeValue.AutoSize = true;
            panelFee.Controls.Add(lblFeeTitle);
            panelFee.Controls.Add(_lblFeeValue);

            _btnCancel.Text = "Cancel";
            _btnCancel.BackColor = Color.FromArgb(241, 245, 249);
            _btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            _btnCancel.FlatStyle = FlatStyle.Flat;
            _btnCancel.FlatAppearance.BorderSize = 0;
            _btnCancel.Font = new Font("Segoe UI", 9.25F);
            _btnCancel.Cursor = Cursors.Hand;
            _btnCancel.Location = new Point(204, 362);
            _btnCancel.Size = new Size(95, 36);
            _btnCancel.DialogResult = DialogResult.Cancel;

            _btnSave.Text = "Save Changes";
            _btnSave.BackColor = Color.FromArgb(37, 99, 235);
            _btnSave.ForeColor = Color.White;
            _btnSave.FlatStyle = FlatStyle.Flat;
            _btnSave.FlatAppearance.BorderSize = 0;
            _btnSave.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            _btnSave.Cursor = Cursors.Hand;
            _btnSave.Location = new Point(309, 362);
            _btnSave.Size = new Size(105, 36);
            _btnSave.Click += BtnSave_Click;

            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            Controls.AddRange(new Control[]
            {
                lblHeader,
                lblName, _txtName,
                lblPhone, _txtPhone,
                lblGender, _cmbGender,
                lblCategory, _cmbCategory,
                lblAddress, _txtAddress,
                panelFee,
                _btnCancel, _btnSave
            });
        }

        private static Label CreateFieldLabel(string text, int x, int y) => new()
        {
            Text = text,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(x, y),
            AutoSize = true
        };

        private void PopulateFields()
        {
            _txtName.Text = _member.FullName;
            _txtPhone.Text = _member.Phone;
            _txtAddress.Text = _member.Address;

            _cmbGender.SelectedIndex = string.Equals(_member.Gender, "Female", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

            if (_member.Category.Contains("Machine", StringComparison.OrdinalIgnoreCase))
                _cmbCategory.SelectedIndex = 1;
            else if (_member.Category.Contains("Dumbbell", StringComparison.OrdinalIgnoreCase))
                _cmbCategory.SelectedIndex = 2;
            else
                _cmbCategory.SelectedIndex = 0;

            UpdateFeePreview();
        }

        private string GetSelectedCategory()
        {
            string raw = _cmbCategory.SelectedItem?.ToString() ?? "Aerobics";
            if (raw.Contains("Machine", StringComparison.OrdinalIgnoreCase)) return "Machine";
            if (raw.Contains("Dumbbell", StringComparison.OrdinalIgnoreCase)) return "Dumbbell";
            return "Aerobics";
        }

        private void UpdateFeePreview()
        {
            decimal fee = GymApiService.GetFeeByCategory(GetSelectedCategory());
            _lblFeeValue.Text = $"{fee:0} ETB";
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            string fullName = _txtName.Text.Trim();
            string phone = _txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Full Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Phone Number cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPhone.Focus();
                return;
            }

            _btnSave.Enabled = false;
            try
            {
                var request = new UpdateMemberRequest
                {
                    FullName = fullName,
                    Phone = phone,
                    Gender = _cmbGender.SelectedItem?.ToString() ?? "Male",
                    Address = _txtAddress.Text.Trim(),
                    Category = GetSelectedCategory()
                };

                var (success, error, updated) = await GymApiService.UpdateMemberAsync(_member.Id, request);
                if (!success || updated == null)
                {
                    MessageBox.Show(error ?? "Unable to update member.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UpdatedMember = updated;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(GymApiService.FormatConnectionError(ex), "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnSave.Enabled = true;
            }
        }
    }
}
