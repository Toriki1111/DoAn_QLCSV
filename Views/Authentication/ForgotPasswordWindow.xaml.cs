using System;
using System.Windows;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Authentication
{
    public partial class ForgotPasswordWindow : Window
    {
        private readonly AuthService _authService;

        public ForgotPasswordWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private async void btnSend_Click(object sender, RoutedEventArgs e)
        {
            var email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowMessage("Vui lòng nhập email!", "#D32F2F");
                txtEmail.Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowMessage("Email không hợp lệ!", "#D32F2F");
                txtEmail.Focus();
                return;
            }

            try
            {
                btnSend.IsEnabled = false;
                btnSend.Content = "Đang gửi...";

                var response = await _authService.ForgotPasswordAsync(email);

                if (response.Success)
                {
                    ShowMessage(
                        "✅ " + response.Message + "\n\n" +
                        "Vui lòng kiểm tra email của bạn để nhận link đặt lại mật khẩu.\n" +
                        "Link sẽ hết hạn sau 1 giờ.",
                        "#4CAF50");
                    txtEmail.IsEnabled = false;
                    btnSend.Visibility = Visibility.Collapsed;
                }
                else
                {
                    ShowMessage("❌ " + response.Message, "#D32F2F");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"❌ Lỗi: {ex.Message}", "#D32F2F");
            }
            finally
            {
                btnSend.IsEnabled = true;
                btnSend.Content = "Gửi Link Đặt Lại";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ShowMessage(string message, string color)
        {
            txtMessage.Text = message;
            pnlMessage.BorderBrush = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
            pnlMessage.Visibility = Visibility.Visible;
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
    }
}
