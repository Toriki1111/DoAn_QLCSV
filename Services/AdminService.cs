using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Services
{
    public class AdminService : BaseApiService
    {
        private new readonly HttpClient _httpClient;

        public AdminService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new System.Uri(ApiConfig.BaseUrl)
            };
        }

        // ===== PHASE 2: Admin Setup - Master Data (ACTIVE) =====

        // Test 7: Create Faculty
        public async Task<FacultyResponse?> CreateFacultyAsync(CreateFacultyRequest request)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PostAsJsonAsync(ApiConfig.Endpoints.Faculties, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<FacultyResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Test 8: Get Faculties List
        public async Task<List<FacultyResponse>?> GetFacultiesAsync()
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.GetAsync(ApiConfig.Endpoints.Faculties);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<List<FacultyResponse>>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Test 52: Get Faculty Details by ID
        public async Task<FacultyResponse?> GetFacultyByIdAsync(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Getting faculty details for ID: {id}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.FacultyById, id);
                var response = await _httpClient.GetAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AdminService] Faculty details response status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] Faculty details response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<FacultyResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    System.Diagnostics.Debug.WriteLine($"[AdminService] Faculty found: {result?.Name}");
                    return result;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] Faculty not found or error: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] GetFacultyById error: {ex.Message}");
                return null;
            }
        }

        // Test 9: Create Major
        public async Task<MajorResponse?> CreateMajorAsync(CreateMajorRequest request)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PostAsJsonAsync(ApiConfig.Endpoints.Majors, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<MajorResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Test 10: Get Majors by Faculty
        public async Task<List<MajorResponse>?> GetMajorsByFacultyAsync(int facultyId)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.GetAsync($"{ApiConfig.Endpoints.Majors}?facultyId={facultyId}");
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<List<MajorResponse>>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Test 54: Get Major Details by ID
        public async Task<MajorResponse?> GetMajorByIdAsync(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Getting major details for ID: {id}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.MajorById, id);
                var response = await _httpClient.GetAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AdminService] Major details response status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] Major details response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<MajorResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    System.Diagnostics.Debug.WriteLine($"[AdminService] Major found: {result?.Name} (Faculty: {result?.FacultyName})");
                    return result;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] Major not found or error: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] GetMajorById error: {ex.Message}");
                return null;
            }
        }

        // Test 11: Create Batch
        public async Task<BatchResponse?> CreateBatchAsync(CreateBatchRequest request)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _httpClient.PostAsJsonAsync(ApiConfig.Endpoints.Batches, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<BatchResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Test 12: Get Batches (with optional graduationYear filter)
        public async Task<List<BatchResponse>?> GetBatchesAsync(int? graduationYear = null)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = ApiConfig.Endpoints.Batches;
                if (graduationYear.HasValue)
                {
                    endpoint += $"?graduationYear={graduationYear.Value}";
                }

                var response = await _httpClient.GetAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<List<BatchResponse>>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Test 50: Get Batch Details by ID
        public async Task<BatchResponse?> GetBatchByIdAsync(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Getting batch details for ID: {id}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.BatchById, id);
                var response = await _httpClient.GetAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AdminService] Batch details response status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] Batch details response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<BatchResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    System.Diagnostics.Debug.WriteLine($"[AdminService] Batch found: {result?.Name} (Graduation: {result?.GraduationYear})");
                    return result;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] Batch not found or error: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] GetBatchById error: {ex.Message}");
                return null;
            }
        }

        // Test 53: Update Faculty
        public async Task<FacultyResponse?> UpdateFacultyAsync(int id, CreateFacultyRequest request)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Updating faculty ID: {id}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] New name: {request.Name}, Description: {request.Description}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.FacultyById, id);
                var response = await _httpClient.PutAsJsonAsync(endpoint, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AdminService] Update faculty response status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] Update faculty response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<FacultyResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    System.Diagnostics.Debug.WriteLine($"[AdminService] Faculty updated successfully: {result?.Name}");
                    return result;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] Faculty update failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] UpdateFaculty error: {ex.Message}");
                return null;
            }
        }

        // Test 61: Delete Faculty
        public async Task<bool> DeleteFacultyAsync(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Deleting faculty ID: {id}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.FacultyById, id);
                var response = await _httpClient.DeleteAsync(endpoint);

                System.Diagnostics.Debug.WriteLine($"[AdminService] Delete faculty response status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"[AdminService] ✅ Faculty {id} deleted successfully");
                    return true;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] ❌ Failed to delete faculty {id}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] DeleteFaculty error: {ex.Message}");
                return false;
            }
        }

        // Test 55: Update Major
        public async Task<MajorResponse?> UpdateMajorAsync(int id, CreateMajorRequest request)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Updating major ID: {id}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] New name: {request.Name}, FacultyId: {request.FacultyId}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.MajorById, id);
                var response = await _httpClient.PutAsJsonAsync(endpoint, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AdminService] Update major response status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] Update major response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<MajorResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    System.Diagnostics.Debug.WriteLine($"[AdminService] Major updated successfully: {result?.Name}");
                    return result;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] Major update failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] UpdateMajor error: {ex.Message}");
                return null;
            }
        }

        // Test 60: Delete Major
        public async Task<bool> DeleteMajorAsync(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Deleting major ID: {id}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.MajorById, id);
                var response = await _httpClient.DeleteAsync(endpoint);

                System.Diagnostics.Debug.WriteLine($"[AdminService] Delete major response status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"[AdminService] ✅ Major {id} deleted successfully");
                    return true;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] ❌ Failed to delete major {id}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] DeleteMajor error: {ex.Message}");
                return false;
            }
        }

        // Test 51: Update Batch
        public async Task<BatchResponse?> UpdateBatchAsync(int id, CreateBatchRequest request)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Updating batch ID: {id}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] New name: {request.Name}, GradYear: {request.GraduationYear}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.BatchById, id);
                var response = await _httpClient.PutAsJsonAsync(endpoint, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AdminService] Update batch response status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[AdminService] Update batch response: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<BatchResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    System.Diagnostics.Debug.WriteLine($"[AdminService] Batch updated successfully: {result?.Name}");
                    return result;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] Batch update failed: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] UpdateBatch error: {ex.Message}");
                return null;
            }
        }

        // Test 59: Delete Batch
        public async Task<bool> DeleteBatchAsync(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Deleting batch ID: {id}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.BatchById, id);
                var response = await _httpClient.DeleteAsync(endpoint);

                System.Diagnostics.Debug.WriteLine($"[AdminService] Delete batch response status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"[AdminService] ✅ Batch {id} deleted successfully");
                    return true;
                }

                System.Diagnostics.Debug.WriteLine($"[AdminService] ❌ Failed to delete batch {id}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] DeleteBatch error: {ex.Message}");
                return false;
            }
        }

        // ===== PHASE 5: Admin User Management (ACTIVE) =====

        // Test 19: Get Users List with Pagination
        public async Task<UserListResponse?> GetUsersAsync(int pageNumber = 1, int pageSize = 10, string? search = null)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Clear();
                    _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = $"{ApiConfig.Endpoints.Users}?pageNumber={pageNumber}&pageSize={pageSize}";
                if (!string.IsNullOrEmpty(search))
                {
                    endpoint += $"&search={System.Uri.EscapeDataString(search)}";
                }

                System.Diagnostics.Debug.WriteLine($"===== GET USERS REQUEST =====");
                System.Diagnostics.Debug.WriteLine($"Endpoint: {endpoint}");
                System.Diagnostics.Debug.WriteLine($"Token: {(string.IsNullOrEmpty(token) ? "EMPTY" : "EXISTS")}");
                System.Diagnostics.Debug.WriteLine($"=============================");

                var response = await _httpClient.GetAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"GetUsers Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"GetUsers Response Body: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<UserListResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"GetUsers failed with status: {response.StatusCode}");
                }
                return null;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetUsers Exception: {ex}");
                return null;
            }
        }

        // Test 20: Get User Details by ID
        public async Task<UserDetailResponse?> GetUserByIdAsync(long userId)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Clear();
                    _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.UserById, userId);

                System.Diagnostics.Debug.WriteLine($"===== GET USER BY ID REQUEST =====");
                System.Diagnostics.Debug.WriteLine($"Endpoint: {endpoint}");
                System.Diagnostics.Debug.WriteLine($"User ID: {userId}");
                System.Diagnostics.Debug.WriteLine($"==================================");

                var response = await _httpClient.GetAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"GetUserById Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"GetUserById Response Body: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<UserDetailResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"GetUserById failed with status: {response.StatusCode}");
                }
                return null;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetUserById Exception: {ex}");
                return null;
            }
        }

        // Test 21: Update User Role (Approve pending user)
        public async Task<UpdateUserRoleResponse> UpdateUserRoleAsync(long userId, string newRole)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Clear();
                    _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var request = new UpdateUserRoleRequest { Role = newRole };
                var endpoint = string.Format(ApiConfig.Endpoints.UserRole, userId);

                System.Diagnostics.Debug.WriteLine($"===== UPDATE USER ROLE REQUEST =====");
                System.Diagnostics.Debug.WriteLine($"Endpoint: {endpoint}");
                System.Diagnostics.Debug.WriteLine($"User ID: {userId}");
                System.Diagnostics.Debug.WriteLine($"New Role: {newRole}");
                System.Diagnostics.Debug.WriteLine($"Token: {(string.IsNullOrEmpty(token) ? "EMPTY" : "EXISTS")}");
                System.Diagnostics.Debug.WriteLine($"====================================");

                var response = await _httpClient.PutAsJsonAsync(endpoint, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"UpdateUserRole Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"UpdateUserRole Response Body: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<UpdateUserRoleResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result ?? new UpdateUserRoleResponse { Success = false, Message = "Invalid response" };
                }
                else
                {
                    try
                    {
                        var errorResult = JsonSerializer.Deserialize<UpdateUserRoleResponse>(responseContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        return errorResult ?? new UpdateUserRoleResponse { Success = false, Message = $"HTTP {response.StatusCode}" };
                    }
                    catch
                    {
                        return new UpdateUserRoleResponse { Success = false, Message = $"HTTP {response.StatusCode}: {responseContent}" };
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateUserRole Exception: {ex}");
                return new UpdateUserRoleResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        // ===== PHASE 10: User Status Management (Tests 41-43) ===

        // Test 41, 43: Update User Status (Activate/Deactivate)
        public async Task<UpdateUserStatusResponse?> UpdateUserStatusAsync(long userId, bool isActive)
        {
            try
            {
                var endpoint = string.Format(ApiConfig.Endpoints.UserStatus, userId);
                Debug.WriteLine($"[AdminService] Updating user {userId} status to {(isActive ? "Active" : "Inactive")}");
                Debug.WriteLine($"[AdminService] PUT {endpoint}");

                var request = new UpdateUserStatusRequest
                {
                    IsActive = isActive
                };

                var result = await PutDirectAsync<UpdateUserStatusResponse>(endpoint, request);

                if (result != null)
                {
                    Debug.WriteLine($"[AdminService] ✅ Status update response - Success: {result.Success}, Message: {result.Message}");
                }
                else
                {
                    Debug.WriteLine($"[AdminService] ❌ Status update failed - null response");
                }

                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AdminService] Exception updating user status: {ex.Message}");
                throw;
            }
        }

        // Test 58: Delete User
        public async Task<bool> DeleteUserAsync(long userId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] Deleting user ID: {userId}");

                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var endpoint = string.Format(ApiConfig.Endpoints.UserById, userId);
                var response = await _httpClient.DeleteAsync(endpoint);

                System.Diagnostics.Debug.WriteLine($"[AdminService] Delete user response status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"[AdminService] ✅ User {userId} deleted successfully");
                    return true;
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[AdminService] ❌ Failed to delete user {userId}: {errorContent}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AdminService] DeleteUser error: {ex.Message}");
                return false;
            }
        }

    }
}
