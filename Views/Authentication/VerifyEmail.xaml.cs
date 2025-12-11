using System;
using System.Windows;
using System.Windows.Input;
using DoAn_QLCSV.Services;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Views.Authentication
{
    public partial class VerifyEmail : Window
    {
        private readonly AuthService _authService;
        private readonly string _email;

        public VerifyEmail(string email)
        {
            InitializeComponent();
            _authService = new AuthService();
            _email = email;
            txtEmailDisplay.Text = email;
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void btnVerify_Click(object sender, RoutedEventArgs e)
        {
            string token = txtToken.Text.Trim();

            if (string.IsNullOrEmpty(token))
            {
                ShowError("Vui lòng nhập mã xác thực!");
                return;
            }

            try
            {
                btnVerify.IsEnabled = false;
                btnVerify.Content = "Đang xác thực...";

                var request = new VerifyEmailRequest { Token = token };
                var response = await _authService.VerifyEmailAsync(request);

                if (response.Success)
                {
                    MessageBox.Show("✓ Xác thực email thành công!\n\nBạn có thể đăng nhập ngay bây giờ.",
                                    "Thành công",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    ShowError(response.Message ?? "Mã xác thực không hợp lệ hoặc đã hết hạn.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Lỗi kết nối: {ex.Message}");
            }
            finally
            {
                btnVerify.IsEnabled = true;
                btnVerify.Content = "✓ Xác Thực";
            }
        }

        private async void btnResend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                btnResend.IsEnabled = false;
                btnResend.Content = "Đang gửi...";

                var response = await _authService.ResendVerificationAsync(_email);

                if (response.Success)
                {
                    MessageBox.Show($"✅ {response.Message}\n\nVui lòng kiểm tra email của bạn.",
                                    "Thành công",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"❌ {response.Message}",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            finally
            {
                btnResend.IsEnabled = true;
                btnResend.Content = "↻ Gửi Lại Mã";
            }
        }

        private void btnSkipForNow_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Bạn sẽ cần xác thực email để sử dụng đầy đủ tính năng.\n\nBạn có chắc muốn bỏ qua?",
                                         "Xác nhận",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
        }
    }
}
