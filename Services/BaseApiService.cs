using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Services
{
    public class BaseApiService
    {
        protected readonly HttpClient _httpClient;
        protected static string? _authToken;

        public BaseApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrEmpty(_authToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authToken);
            }
        }

        public static void SetAuthToken(string token)
        {
            _authToken = token;
        }

        public static string? GetAuthToken()
        {
            return _authToken;
        }

        public static void ClearAuthToken()
        {
            _authToken = null;
        }

        protected async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetAsync(endpoint);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var result = JsonSerializer.Deserialize<ApiResponse<T>>(content, options);
                    return result ?? new ApiResponse<T> { Success = false, Message = "Invalid response" };
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return new ApiResponse<T>
                    {
                        Success = false,
                        Message = "Tài khoản của bạn đang chờ duyệt. Vui lòng liên hệ admin để được kích hoạt.",
                        Errors = new List<string> { "403 Forbidden: Pending user restriction" }
                    };
                }
                else
                {
                    return new ApiResponse<T>
                    {
                        Success = false,
                        Message = $"Error: {response.StatusCode}",
                        Errors = new List<string> { content }
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<T>
                {
                    Success = false,
                    Message = "Network error",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        protected async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object? data = null)
        {
            try
            {
                var json = data != null ? JsonSerializer.Serialize(data) : string.Empty;
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return result ?? new ApiResponse<T> { Success = false, Message = "Invalid response" };
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return new ApiResponse<T>
                    {
                        Success = false,
                        Message = "Tài khoản của bạn đang chờ duyệt. Bạn chưa có quyền thực hiện thao tác này.",
                        Errors = new List<string> { "403 Forbidden: Pending user restriction" }
                    };
                }
                else
                {
                    return new ApiResponse<T>
                    {
                        Success = false,
                        Message = $"Error: {response.StatusCode}",
                        Errors = new List<string> { responseContent }
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<T>
                {
                    Success = false,
                    Message = "Network error",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        protected async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var result = JsonSerializer.Deserialize<ApiResponse<T>>(responseContent, options);
                    return result ?? new ApiResponse<T> { Success = false, Message = "Invalid response" };
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return new ApiResponse<T>
                    {
                        Success = false,
                        Message = "Tài khoản của bạn đang chờ duyệt. Bạn chưa có quyền thực hiện thao tác này.",
                        Errors = new List<string> { "403 Forbidden: Pending user restriction" }
                    };
                }
                else
                {
                    return new ApiResponse<T>
                    {
                        Success = false,
                        Message = $"Error: {response.StatusCode}",
                        Errors = new List<string> { responseContent }
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<T>
                {
                    Success = false,
                    Message = "Network error",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        protected async Task<ApiResponse<bool>> DeleteAsync(string endpoint)
        {
            try
            {
                var response = await _httpClient.DeleteAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return new ApiResponse<bool>
                    {
                        Success = true,
                        Message = "Deleted successfully",
                        Data = true
                    };
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Tài khoản của bạn đang chờ duyệt. Bạn chưa có quyền thực hiện thao tác này.",
                        Errors = new List<string> { "403 Forbidden: Pending user restriction" }
                    };
                }
                else
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = $"Error: {response.StatusCode}",
                        Errors = new List<string> { responseContent }
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Network error",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        protected async Task<T?> GetDirectAsync<T>(string endpoint) where T : class
        {
            try
            {
                var response = await _httpClient.GetAsync(endpoint);
                var content = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[BaseApiService] GET {endpoint}");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Response: {content.Substring(0, Math.Min(500, content.Length))}...");

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var result = JsonSerializer.Deserialize<T>(content, options);
                    return result;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[BaseApiService] Error: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Exception: {ex.Message}");
                return null;
            }
        }

        protected async Task<T?> PutDirectAsync<T>(string endpoint, object? data = null) where T : class
        {
            try
            {
                var json = data != null ? JsonSerializer.Serialize(data) : string.Empty;
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[BaseApiService] PUT {endpoint}");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Response: {responseContent.Substring(0, Math.Min(500, responseContent.Length))}...");

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var result = JsonSerializer.Deserialize<T>(responseContent, options);
                    return result;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[BaseApiService] Error: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Exception: {ex.Message}");
                return null;
            }
        }

        protected async Task<T?> PostDirectAsync<T>(string endpoint, object? data = null) where T : class
        {
            try
            {
                var json = data != null ? JsonSerializer.Serialize(data) : string.Empty;
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[BaseApiService] POST {endpoint}");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Request: {json.Substring(0, Math.Min(300, json.Length))}...");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Response: {responseContent.Substring(0, Math.Min(500, responseContent.Length))}...");

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var result = JsonSerializer.Deserialize<T>(responseContent, options);
                    return result;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[BaseApiService] Error: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Exception: {ex.Message}");
                return null;
            }
        }

        protected async Task<T?> DeleteDirectAsync<T>(string endpoint) where T : class
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] DELETE {endpoint}");

                var response = await _httpClient.DeleteAsync(endpoint);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Response: {responseContent.Substring(0, Math.Min(500, responseContent.Length))}...");

                if (response.IsSuccessStatusCode)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var result = JsonSerializer.Deserialize<T>(responseContent, options);
                    return result;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[BaseApiService] Error: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[BaseApiService] Exception: {ex.Message}");
                return null;
            }
        }
    }
}
