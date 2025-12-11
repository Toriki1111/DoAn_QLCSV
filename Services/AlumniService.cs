using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Services
{
    public class AlumniService : BaseApiService
    {
        public async Task<AlumniProfileResponse?> GetMyProfileAsync()
        {
            try
            {
                Debug.WriteLine($"[AlumniService] Getting my alumni profile");
                Debug.WriteLine($"[AlumniService] Endpoint: {ApiConfig.Endpoints.AlumniMe}");
                Debug.WriteLine($"[AlumniService] Full URL: {ApiConfig.BaseUrl}{ApiConfig.Endpoints.AlumniMe}");
                Debug.WriteLine($"[AlumniService] Token: {(string.IsNullOrEmpty(_authToken) ? "⚠️ MISSING!" : $"Present (length: {_authToken.Length})")}");

                var profile = await GetDirectAsync<AlumniProfileResponse>(ApiConfig.Endpoints.AlumniMe);

                if (profile != null)
                {
                    Debug.WriteLine($"[AlumniService] ✅ Successfully got profile - ID: {profile.Id}, StudentID: {profile.StudentId}");
                    return profile;
                }

                Debug.WriteLine($"[AlumniService] ❌ Failed to get profile - returned null");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlumniService] ❌ Exception getting my profile: {ex.GetType().Name}");
                Debug.WriteLine($"[AlumniService] Message: {ex.Message}");
                Debug.WriteLine($"[AlumniService] StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<AlumniProfileResponse?> UpdateMyProfileAsync(UpdateAlumniProfileRequest request)
        {
            try
            {
                Debug.WriteLine($"[AlumniService] Updating my alumni profile");
                Debug.WriteLine($"[AlumniService] Position: {request.CurrentPosition}, Company: {request.Company}");

                var profile = await PutDirectAsync<AlumniProfileResponse>(ApiConfig.Endpoints.AlumniMe, request);

                if (profile != null)
                {
                    Debug.WriteLine($"[AlumniService] ✅ Successfully updated profile");
                    return profile;
                }

                Debug.WriteLine($"[AlumniService] ❌ Failed to update profile - returned null");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlumniService] Exception updating profile: {ex.Message}");
                throw;
            }
        }

        public async Task<TogglePrivacyResponse?> TogglePrivacyAsync(bool isPublic)
        {
            try
            {
                Debug.WriteLine($"[AlumniService] Toggling privacy to: {isPublic}");

                var request = new TogglePrivacyRequest { IsPublic = isPublic };
                var response = await PutAsync<TogglePrivacyResponse>(ApiConfig.Endpoints.AlumniMePrivacy, request);

                if (response.Success && response.Data != null)
                {
                    Debug.WriteLine($"[AlumniService] Successfully toggled privacy");
                    return response.Data;
                }

                Debug.WriteLine($"[AlumniService] Failed to toggle privacy - Message: {response.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlumniService] Exception toggling privacy: {ex.Message}");
                throw;
            }
        }

        public async Task<AlumniListResponse?> GetAlumniListAsync(int pageNumber = 1, int pageSize = 10,
            string? city = null, string? facultyName = null, int? graduationYear = null)
        {
            try
            {
                var queryParams = new List<string>
                {
                    $"pageNumber={pageNumber}",
                    $"pageSize={pageSize}"
                };

                if (!string.IsNullOrEmpty(city))
                    queryParams.Add($"city={Uri.EscapeDataString(city)}");

                if (!string.IsNullOrEmpty(facultyName))
                    queryParams.Add($"facultyName={Uri.EscapeDataString(facultyName)}");

                if (graduationYear.HasValue)
                    queryParams.Add($"graduationYear={graduationYear.Value}");

                var endpoint = $"{ApiConfig.Endpoints.Alumni}?{string.Join("&", queryParams)}";
                Debug.WriteLine($"[AlumniService] Getting alumni list: {endpoint}");

                var response = await GetAsync<AlumniListResponse>(endpoint);

                if (response.Success && response.Data != null)
                {
                    Debug.WriteLine($"[AlumniService] Successfully got {response.Data.Items.Count} alumni from {response.Data.TotalCount} total");
                    return response.Data;
                }

                Debug.WriteLine($"[AlumniService] Failed to get alumni list - Message: {response.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlumniService] Exception getting alumni list: {ex.Message}");
                throw;
            }
        }

        public async Task<AlumniDetailResponse?> GetAlumniByIdAsync(int id)
        {
            try
            {
                var endpoint = string.Format(ApiConfig.Endpoints.AlumniById, id);
                Debug.WriteLine($"[AlumniService] Getting alumni by ID: {id}");

                var response = await GetAsync<AlumniDetailResponse>(endpoint);

                if (response.Success && response.Data != null)
                {
                    Debug.WriteLine($"[AlumniService] Successfully got alumni: {response.Data.FullName}");
                    return response.Data;
                }

                Debug.WriteLine($"[AlumniService] Failed to get alumni - Message: {response.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlumniService] Exception getting alumni by ID: {ex.Message}");
                throw;
            }
        }
    }
}
