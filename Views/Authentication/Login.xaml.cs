using System;
using System.Windows;
using System.Windows.Input;
using System.Threading.Tasks;
using DoAn_QLCSV.Services;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Views.Admin;
using DoAn_QLCSV.Views.Student;

namespace DoAn_QLCSV.Views.Authentication
{
    public partial class Login : Window
    {
        private readonly AuthService _authService;

        public Login()
        {
            InitializeComponent();
            _authService = new AuthService();
        }


        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }


        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }


        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
            {

                this.WindowState = WindowState.Maximized;


                ((System.Windows.Controls.Button)sender).Content = "❐";



                MainBorder.CornerRadius = new CornerRadius(0);

                MainBorder.BorderThickness = new Thickness(0);
            }
            else
            {

                this.WindowState = WindowState.Normal;


                ((System.Windows.Controls.Button)sender).Content = "☐";



                MainBorder.CornerRadius = new CornerRadius(20);

                MainBorder.BorderThickness = new Thickness(1);
            }
        }
        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {

            string email = txtEmail.Text.Trim();

            string password = txtPasswordVisible.Visibility == System.Windows.Visibility.Visible
                ? txtPasswordVisible.Text.Trim()
                : txtPassword.Password.Trim();

            System.Diagnostics.Debug.WriteLine($"===== LOGIN UI DEBUG =====");
            System.Diagnostics.Debug.WriteLine($"Email from UI: '{email}'");
            System.Diagnostics.Debug.WriteLine($"Password length: {password.Length}");
            System.Diagnostics.Debug.WriteLine($"Password visible field active: {txtPasswordVisible.Visibility == System.Windows.Visibility.Visible}");
            System.Diagnostics.Debug.WriteLine($"==========================");


            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và Mật khẩu.",
                                "Lỗi đăng nhập",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }


            try
            {
                var loginRequest = new LoginRequest
                {
                    Email = email,
                    Password = password
                };

                System.Diagnostics.Debug.WriteLine($"Attempting login with email: {email}");
                var response = await _authService.LoginAsync(loginRequest);

                System.Diagnostics.Debug.WriteLine($"===== LOGIN RESPONSE DEBUG =====");
                System.Diagnostics.Debug.WriteLine($"Success: {response.Success}");
                System.Diagnostics.Debug.WriteLine($"Message: {response.Message}");
                System.Diagnostics.Debug.WriteLine($"Role: {response.Role}");
                System.Diagnostics.Debug.WriteLine($"Token: {(string.IsNullOrEmpty(response.Token) ? "EMPTY" : "EXISTS")}");
                System.Diagnostics.Debug.WriteLine($"ProfileCompleted: {response.ProfileCompleted}");
                System.Diagnostics.Debug.WriteLine($"================================");

                if (response.Success)
                {

                    BaseApiService.SetAuthToken(response.Token);
                    System.Diagnostics.Debug.WriteLine($"Token saved, Role: {response.Role}");

                    txtPassword.Password = ""; // Xóa mật khẩu
                    txtPasswordVisible.Text = "";


                    this.Hide();


                    if (response.Role.ToLower() == "admin")
                    {
                        System.Diagnostics.Debug.WriteLine("Opening Admin Window");
                        AdminWindow adminWindow = new AdminWindow();
                        adminWindow.Show();
                    }
                    else if (response.Role.ToLower() == "alumni" || response.Role.ToLower() == "pending")
                    {
                        System.Diagnostics.Debug.WriteLine($"Opening Student Window, Role: {response.Role}, ProfileCompleted: {response.ProfileCompleted}");


                        if (!response.ProfileCompleted)
                        {
                            System.Diagnostics.Debug.WriteLine("Profile not completed - showing CompleteProfileWindow");

                            var result = MessageBox.Show("Hồ sơ của bạn chưa hoàn thiện.\n\nBạn có muốn hoàn thiện hồ sơ ngay bây giờ?",
                                            "Hoàn thiện hồ sơ",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Question);

                            if (result == MessageBoxResult.Yes)
                            {
                                CompleteProfileWindow completeProfileWindow = new CompleteProfileWindow();
                                bool? dialogResult = completeProfileWindow.ShowDialog();

                                if (dialogResult != true)
                                {

                                    MessageBox.Show("Bạn cần hoàn thiện hồ sơ để tiếp tục sử dụng hệ thống.",
                                                    "Thông báo",
                                                    MessageBoxButton.OK,
                                                    MessageBoxImage.Information);
                                    BaseApiService.SetAuthToken(null);
                                    this.Show();
                                    return;
                                }
                            }
                            else
                            {

                                MessageBox.Show("Bạn cần hoàn thiện hồ sơ để tiếp tục sử dụng hệ thống.",
                                                "Thông báo",
                                                MessageBoxButton.OK,
                                                MessageBoxImage.Information);
                                BaseApiService.SetAuthToken(null);
                                this.Show();
                                return;
                            }
                        }

                        StudentWindow studentWindow = new StudentWindow();
                        studentWindow.Show();
                    }
                    else
                    {
                        MessageBox.Show($"Vai trò người dùng không hợp lệ: '{response.Role}'",
                                        "Lỗi",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error);
                        BaseApiService.SetAuthToken(null);
                        this.Show();
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Login failed: {response.Message}");
                    MessageBox.Show(response.Message ?? "Sai email hoặc mật khẩu!",
                                    "Lỗi đăng nhập",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login exception: {ex}");
                MessageBox.Show($"Lỗi kết nối: {ex.Message}\n\nVui lòng kiểm tra kết nối mạng hoặc server backend.",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }


        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            Register reg = new Register();
            reg.Closed += (s, args) => this.Show();
            reg.ShowDialog();
        }


        private void btnForgotPass_Click(object sender, RoutedEventArgs e)
        {
            var forgotPasswordWindow = new ForgotPasswordWindow();
            forgotPasswordWindow.ShowDialog();
        }


        private void btnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            var resetPasswordWindow = new ResetPasswordWindow();
            resetPasswordWindow.ShowDialog();
        }


        private void btnTogglePassword_Click(object sender, RoutedEventArgs e)
        {
            if (txtPassword.Visibility == System.Windows.Visibility.Visible)
            {

                txtPasswordVisible.Text = txtPassword.Password;
                txtPasswordVisible.Visibility = System.Windows.Visibility.Visible;
                txtPassword.Visibility = System.Windows.Visibility.Collapsed;
                btnTogglePassword.Content = "🙈"; // Eye closed
            }
            else
            {

                txtPassword.Password = txtPasswordVisible.Text;
                txtPassword.Visibility = System.Windows.Visibility.Visible;
                txtPasswordVisible.Visibility = System.Windows.Visibility.Collapsed;
                btnTogglePassword.Content = "👁"; // Eye open
            }
        }
    }
}