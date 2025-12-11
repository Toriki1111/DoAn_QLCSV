using System;
using System.Windows;
using System.Windows.Input;
using DoAn_QLCSV.Services;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Views.Authentication
{
    public partial class Register : Window
    {
        private readonly AuthService _authService;
        private bool _isVerifying = false;

        public Register()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            if (!_isVerifying)
            {
                Login login = new Login();
                login.Show();
            }
            this.Close();
        }

        private void btnBackToLogin_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            string fullname = txtFullname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;
            string confirmPass = txtConfirmPass.Password;

            if (string.IsNullOrEmpty(fullname) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, Email và Mật khẩu!",
                                "Thiếu thông tin",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Địa chỉ email không hợp lệ!",
                                "Lỗi email",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            if (password != confirmPass)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!",
                                "Lỗi mật khẩu",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            try
            {
                var registerRequest = new RegisterRequest
                {
                    Email = email,
                    Password = password,
                    FullName = fullname
                };

                var response = await _authService.RegisterAsync(registerRequest);

                if (response.Success)
                {
                    MessageBox.Show($"✓ Đăng ký thành công!\n\nMã người dùng: {response.UserId}\n\nChúng tôi đã gửi email xác thực đến:\n{email}\n\nVui lòng kiểm tra hộp thư để xác thực tài khoản.",
                                    "Đăng ký thành công",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                    OpenVerifyEmailWindow(email);
                }
                else
                {
                    HandleRegistrationError(response.Message, email);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}\n\nVui lòng kiểm tra kết nối mạng hoặc server backend.",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void OpenVerifyEmailWindow(string email)
        {
            _isVerifying = true;
            this.Hide();

            VerifyEmail verifyWindow = new VerifyEmail(email);
            verifyWindow.Closed += (s, args) =>
            {
                Login login = new Login();
                login.Show();
                this.Close();
            };
            verifyWindow.Show();
            verifyWindow.Activate();
            verifyWindow.Focus();
        }

        private void HandleRegistrationError(string? message, string email)
        {
            string errorMessage = message ?? "Đăng ký thất bại. Vui lòng thử lại.";

            if (errorMessage.ToLower().Contains("conflict") ||
                errorMessage.ToLower().Contains("already exists") ||
                errorMessage.ToLower().Contains("đã tồn tại"))
            {
                var result = MessageBox.Show($"Email '{email}' đã được đăng ký!\n\nEmail này có thể chưa được xác thực.\n\nBạn có muốn xác thực email này không?",
                                            "Email đã tồn tại",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    OpenVerifyEmailWindow(email);
                }
            }
            else
            {
                MessageBox.Show(errorMessage,
                                "Lỗi đăng ký",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
}