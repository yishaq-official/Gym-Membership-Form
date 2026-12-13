using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using GymMembership.Models;

namespace GymMembership.Services
{
    /// <summary>
    /// HTTP client service that connects the WinForms desktop app to GymMembership.API.
    /// </summary>
    public static class GymApiService
    {
        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("http://localhost:5220/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

        public static AdminProfile? CurrentAdmin { get; private set; }

        public static decimal GetFeeByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return 500m;

            if (category.Contains("Dumbbell", StringComparison.OrdinalIgnoreCase))
                return 400m;

            return 500m;
        }

        // --- Auth & Admin Profile ---

        public static async Task<(bool Success, string? Error, AdminProfile? Admin)> LoginAsync(string username, string password)
        {
            var payload = new LoginRequest
            {
                Username = username,
                Password = password
            };

            var response = await _http.PostAsJsonAsync("api/auth/login", payload, _jsonOptions);
            if (!response.IsSuccessStatusCode)
            {
                string error = await ReadErrorMessageAsync(response, "Invalid username or password.");
                return (false, error, null);
            }

            var admin = await response.Content.ReadFromJsonAsync<AdminProfile>(_jsonOptions);
            CurrentAdmin = admin;
            return (true, null, admin);
        }

        public static void Logout()
        {
            CurrentAdmin = null;
        }

        public static async Task<AdminProfile?> GetAdminProfileAsync(int adminId)
        {
            var response = await _http.GetAsync($"api/admins/{adminId}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<AdminProfile>(_jsonOptions);
        }

        public static async Task<(bool Success, string? Error, AdminProfile? Profile)> UpdateAdminProfileAsync(int adminId, UpdateAdminProfileRequest request)
        {
            var response = await _http.PutAsJsonAsync($"api/admins/{adminId}", request, _jsonOptions);
            if (!response.IsSuccessStatusCode)
            {
                string error = await ReadErrorMessageAsync(response, "Failed to update profile.");
                return (false, error, null);
            }

            var updated = await response.Content.ReadFromJsonAsync<AdminProfile>(_jsonOptions);
            if (updated != null && CurrentAdmin != null && CurrentAdmin.Id == updated.Id)
            {
                CurrentAdmin = updated;
            }

            return (true, null, updated);
        }

        public static async Task<(bool Success, string? Error)> ChangePasswordAsync(int adminId, ChangePasswordRequest request)
        {
            var response = await _http.PutAsJsonAsync($"api/admins/{adminId}/password", request, _jsonOptions);
            if (!response.IsSuccessStatusCode)
            {
                string error = await ReadErrorMessageAsync(response, "Failed to change password.");
                return (false, error);
            }

            return (true, null);
        }

        // --- Dashboard ---

        public static async Task<DashboardSummary> GetDashboardSummaryAsync(int recentCount = 5)
        {
            var summary = await _http.GetFromJsonAsync<DashboardSummary>($"api/dashboard/summary?recentCount={recentCount}", _jsonOptions);
            return summary ?? new DashboardSummary();
        }

        // --- Members ---

        public static async Task<List<MemberModel>> GetMembersAsync(string? search = null, string? status = null, string? category = null)
        {
            var queryParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
                queryParts.Add($"search={Uri.EscapeDataString(search.Trim())}");

            if (!string.IsNullOrWhiteSpace(status) && !status.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                queryParts.Add($"status={Uri.EscapeDataString(status.Trim())}");

            if (!string.IsNullOrWhiteSpace(category) && !category.StartsWith("All", StringComparison.OrdinalIgnoreCase))
                queryParts.Add($"category={Uri.EscapeDataString(category.Trim())}");

            string url = queryParts.Count > 0
                ? $"api/members?{string.Join("&", queryParts)}"
                : "api/members";

            var members = await _http.GetFromJsonAsync<List<MemberModel>>(url, _jsonOptions);
            return members ?? new List<MemberModel>();
        }

        public static async Task<(bool Success, string? Error, MemberModel? Member)> CreateMemberAsync(CreateMemberRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/members", request, _jsonOptions);
            if (!response.IsSuccessStatusCode)
            {
                string error = await ReadErrorMessageAsync(response, "Failed to register member.");
                return (false, error, null);
            }

            var created = await response.Content.ReadFromJsonAsync<MemberModel>(_jsonOptions);
            return (true, null, created);
        }

        public static async Task<(bool Success, string? Error, MemberModel? Member)> UpdateMemberAsync(int id, UpdateMemberRequest request)
        {
            var response = await _http.PutAsJsonAsync($"api/members/{id}", request, _jsonOptions);
            if (!response.IsSuccessStatusCode)
            {
                string error = await ReadErrorMessageAsync(response, "Failed to update member.");
                return (false, error, null);
            }

            var updated = await response.Content.ReadFromJsonAsync<MemberModel>(_jsonOptions);
            return (true, null, updated);
        }

        public static async Task<(bool Success, string? Error, MemberModel? Member)> RenewMemberAsync(int id, int months = 1)
        {
            var response = await _http.PostAsJsonAsync($"api/members/{id}/renew", new RenewMemberRequest { Months = months }, _jsonOptions);
            if (!response.IsSuccessStatusCode)
            {
                string error = await ReadErrorMessageAsync(response, "Failed to renew membership.");
                return (false, error, null);
            }

            var renewed = await response.Content.ReadFromJsonAsync<MemberModel>(_jsonOptions);
            return (true, null, renewed);
        }

        public static async Task<(bool Success, string? Error)> DeleteMemberAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/members/{id}");
            if (!response.IsSuccessStatusCode)
            {
                string error = await ReadErrorMessageAsync(response, "Failed to delete member.");
                return (false, error);
            }

            return (true, null);
        }

        public static string FormatConnectionError(Exception ex) =>
            ex is TaskCanceledException
                ? "The request to the API server timed out. Please try again."
                : $"Unable to reach the API server at {_http.BaseAddress}.\nPlease make sure GymMembership.API is running.\n\nDetails: {ex.Message}";

        private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, string fallback)
        {
            try
            {
                string raw = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(raw))
                    return fallback;

                using var doc = JsonDocument.Parse(raw);
                var root = doc.RootElement;

                if (root.TryGetProperty("message", out var msgProp) && msgProp.ValueKind == JsonValueKind.String)
                {
                    string? msg = msgProp.GetString();
                    if (!string.IsNullOrWhiteSpace(msg))
                        return msg;
                }

                if (root.TryGetProperty("errors", out var errorsProp) && errorsProp.ValueKind == JsonValueKind.Object)
                {
                    foreach (var field in errorsProp.EnumerateObject())
                    {
                        if (field.Value.ValueKind == JsonValueKind.Array && field.Value.GetArrayLength() > 0)
                        {
                            string? firstError = field.Value[0].GetString();
                            if (!string.IsNullOrWhiteSpace(firstError))
                                return firstError;
                        }
                    }
                }

                if (root.TryGetProperty("title", out var titleProp) && titleProp.ValueKind == JsonValueKind.String)
                {
                    string? title = titleProp.GetString();
                    if (!string.IsNullOrWhiteSpace(title))
                        return title;
                }
            }
            catch
            {
                // Ignore JSON parse errors on unexpected error payloads.
            }

            return response.StatusCode == HttpStatusCode.Unauthorized
                ? "Invalid username or password."
                : fallback;
        }
    }
}
