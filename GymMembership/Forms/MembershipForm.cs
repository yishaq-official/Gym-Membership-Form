using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GymMembership.Models;
using GymMembership.Services;

namespace GymMembership.Forms
{
    public partial class MembershipForm : Form
    {
        private bool _isInitializing = true;

        public MembershipForm()
        {
            InitializeComponent();
        }

        private async void MembershipForm_Load(object? sender, EventArgs e)
        {
            _isInitializing = true;
            try
            {
                if (cmbStatusFilter.Items.Count > 0)
                    cmbStatusFilter.SelectedIndex = 0;

                if (cmbPlanFilter.Items.Count > 0)
                    cmbPlanFilter.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }

            await LoadMembersDataAsync();
        }

        /// <summary>
        /// Reads members and KPI totals from GymMembership.API, applies active filters, and binds to dgvMembers.
        /// </summary>
        public async Task LoadMembersDataAsync()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string status = cmbStatusFilter.SelectedItem?.ToString() ?? "All Statuses";
                string category = cmbPlanFilter.SelectedItem?.ToString() ?? "All Categories";

                var summaryTask = GymApiService.GetDashboardSummaryAsync(recentCount: 1);
                var membersTask = GymApiService.GetMembersAsync(search, status, category);

                await Task.WhenAll(summaryTask, membersTask);

                var summary = summaryTask.Result;
                var members = membersTask.Result;

                // Update top KPI cards
                lblTotalCount.Text = summary.TotalMembersCount.ToString();
                lblActiveCount.Text = summary.ActiveMembersCount.ToString();
                lblExpiredCount.Text = summary.ExpiredMembersCount.ToString();

                // Populate DataGridView
                dgvMembers.Rows.Clear();
                foreach (var m in members)
                {
                    string memberCode = string.IsNullOrWhiteSpace(m.MemberCode) ? $"MEM-{100 + m.Id}" : m.MemberCode;
                    string statusDisplay = m.IsActive ? "🟢 Active" : "🔴 Expired";
                    string planDisplay = $"{m.Category} ({m.MonthlyFee:0} ETB)";

                    int rowIndex = dgvMembers.Rows.Add(
                        memberCode,
                        m.FullName,
                        m.Phone,
                        planDisplay,
                        m.RegistrationDate.ToString("dd MMM yyyy"),
                        m.ExpirationDate.ToString("dd MMM yyyy"),
                        statusDisplay
                    );
                    dgvMembers.Rows[rowIndex].Tag = m;
                }

                lblSummary.Text = $"Displaying {dgvMembers.Rows.Count} of {summary.TotalMembersCount} member(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(GymApiService.FormatConnectionError(ex), "Members Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void FilterChanged(object? sender, EventArgs e)
        {
            if (_isInitializing) return;
            await LoadMembersDataAsync();
        }

        private async void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (_isInitializing) return;
            await LoadMembersDataAsync();
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await LoadMembersDataAsync();
        }

        private void btnNewMember_Click(object? sender, EventArgs e)
        {
            // Redirect to RegisterForm
            MainForm? main = this.FindForm() as MainForm ?? this.ParentForm as MainForm;
            main?.LoadForm(new RegisterForm());
        }

        private async void btnRenew_Click(object? sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0 || dgvMembers.SelectedRows[0].Tag is not MemberModel selected)
            {
                MessageBox.Show("Please select a member row from the table first.", "Renew Membership", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnRenew.Enabled = false;
            try
            {
                var (success, error, renewed) = await GymApiService.RenewMemberAsync(selected.Id, 1);
                if (!success || renewed == null)
                {
                    MessageBox.Show(error ?? "Failed to renew membership.", "Renewal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string memberCode = string.IsNullOrWhiteSpace(renewed.MemberCode) ? $"MEM-{100 + renewed.Id}" : renewed.MemberCode;

                MessageBox.Show(
                    $"Membership for {renewed.FullName} ({memberCode}) renewed successfully for 1 month!\n\n" +
                    $"• Registration/Renewal: {renewed.RegistrationDate:dd MMM yyyy}\n" +
                    $"• New Expiration Date: {renewed.ExpirationDate:dd MMM yyyy}\n" +
                    $"• Status: Active",
                    "Renewal Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadMembersDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(GymApiService.FormatConnectionError(ex), "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRenew.Enabled = true;
            }
        }

        private async void btnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0 || dgvMembers.SelectedRows[0].Tag is not MemberModel selected)
            {
                MessageBox.Show("Please select a member row to edit.", "Edit Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var editDialog = new EditMemberForm(selected);
            if (editDialog.ShowDialog(this) == DialogResult.OK && editDialog.UpdatedMember != null)
            {
                string memberCode = string.IsNullOrWhiteSpace(editDialog.UpdatedMember.MemberCode)
                    ? $"MEM-{100 + editDialog.UpdatedMember.Id}"
                    : editDialog.UpdatedMember.MemberCode;

                MessageBox.Show(
                    $"Member {editDialog.UpdatedMember.FullName} ({memberCode}) updated successfully!",
                    "Member Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadMembersDataAsync();
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0 || dgvMembers.SelectedRows[0].Tag is not MemberModel selected)
            {
                MessageBox.Show("Please select a member row to delete.", "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string memberCode = string.IsNullOrWhiteSpace(selected.MemberCode) ? $"MEM-{100 + selected.Id}" : selected.MemberCode;

            var confirm = MessageBox.Show(
                $"Are you sure you want to remove member '{selected.FullName}' ({memberCode}) from the system?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            btnDelete.Enabled = false;
            try
            {
                var (success, error) = await GymApiService.DeleteMemberAsync(selected.Id);
                if (!success)
                {
                    MessageBox.Show(error ?? "Failed to delete member.", "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                await LoadMembersDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(GymApiService.FormatConnectionError(ex), "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            if (dgvMembers.Rows.Count == 0)
            {
                MessageBox.Show("There are no member records to export.", "Export Members", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Title = "Export Members to CSV",
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FileName = $"gym_members_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                DefaultExt = "csv"
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("MemberCode,FullName,Phone,Gender,Address,Category,MonthlyFeeETB,RegistrationDate,ExpirationDate,Status");

                int exportedCount = 0;
                foreach (DataGridViewRow row in dgvMembers.Rows)
                {
                    if (row.Tag is not MemberModel m) continue;

                    string memberCode = string.IsNullOrWhiteSpace(m.MemberCode) ? $"MEM-{100 + m.Id}" : m.MemberCode;
                    sb.AppendLine(string.Join(",",
                        EscapeCsv(memberCode),
                        EscapeCsv(m.FullName),
                        EscapeCsv(m.Phone),
                        EscapeCsv(m.Gender),
                        EscapeCsv(m.Address),
                        EscapeCsv(m.Category),
                        m.MonthlyFee.ToString("0.00"),
                        m.RegistrationDate.ToString("yyyy-MM-dd"),
                        m.ExpirationDate.ToString("yyyy-MM-dd"),
                        EscapeCsv(m.Status)
                    ));
                    exportedCount++;
                }

                File.WriteAllText(saveDialog.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

                MessageBox.Show(
                    $"Exported {exportedCount} member(s) to:\n{saveDialog.FileName}",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export CSV:\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "\"\"";
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }
}
