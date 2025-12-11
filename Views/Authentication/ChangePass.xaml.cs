using System.Windows;
using System.Windows.Input;
using DoAn_QLCSV.Services;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Views.Authentication
{
    public partial class ChangePasswordWindow : Window
    {
        private readonly AuthService _authService;

        public ChangePasswordWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) this.DragMove();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string oldPass = txtOldPass.Password;
            string newPass = txtNewPass.Password;
            string confirmPass = txtConfirmPass.Password;

            
            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            if (newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            try
            {
                var request = new ChangePasswordRequest
                {
                    OldPassword = oldPass,
                    NewPassword = newPass
                };

                var response = await _authService.ChangePasswordAsync(request);

                if (response.Success)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(response.Message ?? "Đổi mật khẩu thất bại. Vui lòng kiểm tra lại mật khẩu cũ.",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
}