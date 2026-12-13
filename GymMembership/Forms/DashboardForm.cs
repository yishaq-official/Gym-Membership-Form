using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using GymMembership.Services;

namespace GymMembership.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            this.Load += DashboardForm_Load;
        }

        private async void DashboardForm_Load(object? sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        /// <summary>
        /// Loads live counts, revenue in ETB, facility status, and recent members from GymMembership.API.
        /// </summary>
        public async Task LoadDashboardDataAsync()
        {
            try
            {
                var summary = await GymApiService.GetDashboardSummaryAsync(recentCount: 10);

                // 1. KPI Cards (Live from API / SQL Server)
                lblTotalValue.Text = summary.TotalMembersCount.ToString();
                lblTotalSub.Text = $"{summary.ActiveMembersCount} Active / {summary.ExpiredMembersCount} Expired";

                lblActiveValue.Text = summary.ActiveMembersCount.ToString();
                int activePct = summary.TotalMembersCount > 0
                    ? (summary.ActiveMembersCount * 100 / summary.TotalMembersCount)
                    : 0;
                lblActiveSub.Text = $"{activePct}% active subscriber rate";

                lblVisitsValue.Text = summary.TodayVisits.ToString();
                lblVisitsSub.Text = string.IsNullOrWhiteSpace(summary.PeakHours)
                    ? "Peak: --"
                    : $"Peak: {summary.PeakHours}";

                lblRevenueValue.Text = $"{summary.TotalMonthlyRevenue:N0} ETB";
                lblRevenueSub.Text = "▲ Total active monthly revenue";

                // 2. Facility Live Status (Live from SQL Server)
                lblCapacity.Text = $"👥 Gym Capacity: {summary.CapacityPercentage}% Full";
                lblTrainers.Text = $"🏃 On Floor: {summary.CurrentVisitors} / {summary.MaxCapacity} Visitors";
                lblLockers.Text = $"⏳ Expiring (7d): {summary.ExpiringSoonCount} Member(s)";

                // 3. Recent Member Activity Table
                dgvRecentActivity.Rows.Clear();
                foreach (var m in summary.RecentMembers)
                {
                    string memberCode = string.IsNullOrWhiteSpace(m.MemberCode) ? $"MEM-{100 + m.Id}" : m.MemberCode;
                    string statusDisplay = m.IsActive ? "🟢 Active" : "🔴 Expired";
                    string dateDisplay = m.RegistrationDate.ToString("dd MMM yyyy");
                    string planDisplay = $"{m.Category} ({m.MonthlyFee:0} ETB)";

                    dgvRecentActivity.Rows.Add(
                        memberCode,
                        m.FullName,
                        planDisplay,
                        dateDisplay,
                        statusDisplay
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(GymApiService.FormatConnectionError(ex), "Dashboard Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnQuickRegister_Click(object sender, EventArgs e)
        {
            // Redirects to RegisterForm inside MainForm
            MainForm? mainForm = this.FindForm() as MainForm ?? this.ParentForm as MainForm;
            mainForm?.LoadForm(new RegisterForm());
        }

        private void btnQuickRenew_Click(object sender, EventArgs e)
        {
            // Redirects to MembershipForm inside MainForm
            MainForm? mainForm = this.FindForm() as MainForm ?? this.ParentForm as MainForm;
            mainForm?.LoadForm(new MembershipForm());
        }

        private void btnQuickMembers_Click(object sender, EventArgs e)
        {
            // Redirects to MembershipForm inside MainForm
            MainForm? mainForm = this.FindForm() as MainForm ?? this.ParentForm as MainForm;
            mainForm?.LoadForm(new MembershipForm());
        }
    }
}
