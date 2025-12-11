using System;
using System.Windows;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Authentication
{
    public partial class ResetPasswordWindow : Window
    {
        private readonly AuthService _authService;

        public ResetPasswordWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private async void btnReset_Click(object sender, RoutedEventArgs e)
        {
            var token = txtToken.Text.Trim();
            var newPassword = txtNewPassword.Password;
            var confirmPassword = txtConfirmPassword.Password;

            if (string.IsNullOrWhiteSpace(token))
            {
                ShowMessage("Vui lòng nhập token từ email!", "#D32F2F");
                txtToken.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ShowMessage("Vui lòng nhập mật khẩu mới!", "#D32F2F");
                txtNewPassword.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                ShowMessage("Mật khẩu xác nhận không khớp!", "#D32F2F");
                txtConfirmPassword.Focus();
                return;
            }

            if (newPassword.Length < 8)
            {
                ShowMessage("Mật khẩu phải có ít nhất 8 ký tự!", "#D32F2F");
                txtNewPassword.Focus();
                return;
            }

            if (!IsStrongPassword(newPassword))
            {
                ShowMessage(
                    "Mật khẩu phải chứa:\n" +
                    "• Ít nhất 1 chữ hoa\n" +
                    "• Ít nhất 1 chữ thường\n" +
                    "• Ít nhất 1 số\n" +
                    "• Ít nhất 1 ký tự đặc biệt (@$!%*?&)",
                    "#D32F2F");
                return;
            }

            try
            {
                btnReset.IsEnabled = false;
                btnReset.Content = "Đang xử lý...";

                var response = await _authService.ResetPasswordAsync(token, newPassword);

                if (response.Success)
                {
                    ShowMessage(
                        "✅ " + response.Message + "\n\n" +
                        "Bạn có thể đăng nhập với mật khẩu mới ngay bây giờ!",
                        "#4CAF50");

                    txtToken.IsEnabled = false;
                    txtNewPassword.IsEnabled = false;
                    txtConfirmPassword.IsEnabled = false;
                    btnReset.Visibility = Visibility.Collapsed;

                    await System.Threading.Tasks.Task.Delay(3000);
                    DialogResult = true;
                    Close();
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
                btnReset.IsEnabled = true;
                btnReset.Content = "Đặt Lại Mật Khẩu";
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

        private bool IsStrongPassword(string password)
        {
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if ("@$!%*?&".Contains(c.ToString())) hasSpecial = true;
            }

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
    }
}
