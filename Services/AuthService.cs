using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Services
{
    public class AuthService : BaseApiService
    {
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request);
                System.Diagnostics.Debug.WriteLine($"===== SENDING LOGIN REQUEST =====");
                System.Diagnostics.Debug.WriteLine($"URL: {ApiConfig.Endpoints.Login}");
                System.Diagnostics.Debug.WriteLine($"Email: {request.Email}");
                System.Diagnostics.Debug.WriteLine($"Password Length: {request.Password?.Length ?? 0}");
                System.Diagnostics.Debug.WriteLine($"JSON Payload: {json}");
                System.Diagnostics.Debug.WriteLine($"================================");

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(ApiConfig.Endpoints.Login, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"Login Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Login Response Body: {responseContent}");

                if (!response.IsSuccessStatusCode)
                {
                    try
                    {
                        var errorResult = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        return errorResult ?? new LoginResponse { Success = false, Message = $"HTTP {response.StatusCode}: {responseContent}" };
                    }
                    catch
                    {
                        return new LoginResponse { Success = false, Message = $"HTTP {response.StatusCode}: {responseContent}" };
                    }
                }

                var result = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new LoginResponse { Success = false, Message = "Invalid response" };
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login Exception: {ex}");
                return new LoginResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(ApiConfig.Endpoints.Register, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<RegisterResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new RegisterResponse { Success = false, Message = "Invalid response" };
            }
            catch (System.Exception ex)
            {
                return new RegisterResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<VerifyEmailResponse> VerifyEmailAsync(VerifyEmailRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(ApiConfig.Endpoints.VerifyEmail, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<VerifyEmailResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new VerifyEmailResponse { Success = false, Message = "Invalid response" };
            }
            catch (System.Exception ex)
            {
                return new VerifyEmailResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<UserProfileResponse?> GetMyInfoAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(ApiConfig.Endpoints.Me);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<UserProfileResponse>(responseContent, new JsonSerializerOptions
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

        public async Task<CompleteProfileResponse> CompleteProfileAsync(CompleteProfileRequest request)
        {
            try
            {
                var token = BaseApiService.GetAuthToken();
                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var json = JsonSerializer.Serialize(request);
                System.Diagnostics.Debug.WriteLine($"===== COMPLETE PROFILE REQUEST =====");
                System.Diagnostics.Debug.WriteLine($"JSON Payload: {json}");
                System.Diagnostics.Debug.WriteLine($"Token: {(string.IsNullOrEmpty(token) ? "EMPTY" : "EXISTS")}");
                System.Diagnostics.Debug.WriteLine($"====================================");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(ApiConfig.Endpoints.CompleteProfile, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"Complete Profile Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Complete Profile Response Body: {responseContent}");

                if (!response.IsSuccessStatusCode)
                {
                    try
                    {
                        var errorResult = JsonSerializer.Deserialize<CompleteProfileResponse>(responseContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                        return errorResult ?? new CompleteProfileResponse { Success = false, Message = $"HTTP {response.StatusCode}: {responseContent}" };
                    }
                    catch
                    {
                        return new CompleteProfileResponse { Success = false, Message = $"HTTP {response.StatusCode}: {responseContent}" };
                    }
                }

                var result = JsonSerializer.Deserialize<CompleteProfileResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new CompleteProfileResponse { Success = false, Message = "Invalid response" };
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Complete Profile Exception: {ex}");
                return new CompleteProfileResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<ResendVerificationResponse> ResendVerificationAsync(string email)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Resending verification to: {email}");

                var request = new ResendVerificationRequest { Email = email };
                var response = await _httpClient.PostAsJsonAsync(ApiConfig.Endpoints.ResendVerification, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AuthService] Resend verification response: {responseContent}");

                var result = JsonSerializer.Deserialize<ResendVerificationResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new ResendVerificationResponse { Success = false, Message = "Invalid response" };
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Resend verification error: {ex.Message}");
                return new ResendVerificationResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<ForgotPasswordResponse> ForgotPasswordAsync(string email)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Forgot password request for: {email}");

                var request = new ForgotPasswordRequest { Email = email };
                var response = await _httpClient.PostAsJsonAsync(ApiConfig.Endpoints.ForgotPassword, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AuthService] Forgot password response: {responseContent}");

                var result = JsonSerializer.Deserialize<ForgotPasswordResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new ForgotPasswordResponse { Success = false, Message = "Invalid response" };
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Forgot password error: {ex.Message}");
                return new ForgotPasswordResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<ResetPasswordResponse> ResetPasswordAsync(string token, string newPassword)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Reset password with token: {token.Substring(0, Math.Min(10, token.Length))}...");

                var request = new ResetPasswordRequest
                {
                    Token = token,
                    NewPassword = newPassword
                };
                var response = await _httpClient.PostAsJsonAsync(ApiConfig.Endpoints.ResetPassword, request);
                var responseContent = await response.Content.ReadAsStringAsync();

                System.Diagnostics.Debug.WriteLine($"[AuthService] Reset password response: {responseContent}");

                var result = JsonSerializer.Deserialize<ResetPasswordResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new ResetPasswordResponse { Success = false, Message = "Invalid response" };
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Reset password error: {ex.Message}");
                return new ResetPasswordResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<ChangePasswordResponse> ChangePasswordAsync(ChangePasswordRequest request)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Changing password...");
                System.Diagnostics.Debug.WriteLine($"[AuthService] Old password length: {request.OldPassword?.Length}");
                System.Diagnostics.Debug.WriteLine($"[AuthService] New password length: {request.NewPassword?.Length}");

                var response = await PostDirectAsync<ChangePasswordResponse>(ApiConfig.Endpoints.ChangePassword, request);

                if (response != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[AuthService] Change password response: Success={response.Success}, Message={response.Message}");
                    return response;
                }

                System.Diagnostics.Debug.WriteLine("[AuthService] Change password returned null response");
                return new ChangePasswordResponse { Success = false, Message = "No response from server" };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Change password error: {ex.Message}");
                return new ChangePasswordResponse { Success = false, Message = $"Error: {ex.Message}" };
            }
        }

        public async Task<LogoutResponse> LogoutAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[AuthService] Logging out...");

                var response = await PostDirectAsync<LogoutResponse>(ApiConfig.Endpoints.Logout, new { });

                if (response != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[AuthService] Logout response: Success={response.Success}, Message={response.Message}");

                    ClearAuthToken();
                    System.Diagnostics.Debug.WriteLine("[AuthService] Token cleared from client");

                    return response;
                }

                System.Diagnostics.Debug.WriteLine("[AuthService] Logout returned null response");
                ClearAuthToken();
                return new LogoutResponse { Success = true, Message = "Đăng xuất thành công" };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Logout error: {ex.Message}");
                ClearAuthToken();
                return new LogoutResponse { Success = true, Message = "Đăng xuất thành công" };
            }
        }
    }
}
