using System.Windows;
using System.Windows.Controls; // Cần để dùng UserControl
using System.Windows.Input;    // Cần để xử lý kéo thả cửa sổ
using DoAn_QLCSV.Services;     // Cần để gọi AuthService
using DoAn_QLCSV.Views.Authentication;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
        }






        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }


        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }


        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Normal)
            {
                this.WindowState = WindowState.Maximized;

                MainBorder.CornerRadius = new CornerRadius(0);
            }
            else
            {
                this.WindowState = WindowState.Normal;

                MainBorder.CornerRadius = new CornerRadius(15);
            }
        }


        private async void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var authService = new AuthService();
                    var response = await authService.LogoutAsync();

                    System.Diagnostics.Debug.WriteLine($"[AdminWindow] Logout: {response.Message}");


                    Login login = new Login();
                    login.Show();

                    this.Close();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[AdminWindow] Logout error: {ex.Message}");

                    Login login = new Login();
                    login.Show();
                    this.Close();
                }
            }
        }






        private void LoadView(UserControl view, string title)
        {
            MainContent.Content = view;
            lblTitle.Text = "← " + title; // Cập nhật tiêu đề góc trên
        }


        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = null; // Xóa nội dung để hiện màn hình chào mừng mặc định
            lblTitle.Text = "← Trang Chủ";
        }


        private void btnCuuSV_Click(object sender, RoutedEventArgs e)
        {


            LoadView(new StudentList(), "Quản lý Cựu Sinh Viên");
        }


        private void btnThongKe_Click(object sender, RoutedEventArgs e)
        {
            LoadView(new ThongKe(), "Danh Sách Thống Kê");
        }


        private void btnSuKien_Click(object sender, RoutedEventArgs e)
        {
            LoadView(new SuKien(), "Danh Sách Sự Kiện");
        }

        private void btnChangePass_Click(object sender, RoutedEventArgs e)
        {
            ChangePasswordWindow changePass = new ChangePasswordWindow();
            changePass.ShowDialog();
        }
        private void btnUserRole_Click(object sender, RoutedEventArgs e)
        {
            LoadView(new UserManagement(), "Phân Quyền Tài Khoản");
        }

        private void btnAcademic_Click(object sender, RoutedEventArgs e)
        {
            LoadView(new AcademicManagement(), "Quản Lý Khoa & Ngành");
        }

        private void btnBatch_Click(object sender, RoutedEventArgs e)
        {
            LoadView(new BatchManagement(), "Quản Lý Khóa Sinh Viên");
        }
    }
}