using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class UserManagement : UserControl
    {
        private readonly AdminService _adminService;
        private List<UserListItem> _users;
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalCount = 0;

        public UserManagement()
        {
            InitializeComponent();
            _adminService = new AdminService();
            _users = new List<UserListItem>();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("===== UserManagement LoadData START =====");
                var search = txtSearch?.Text?.Trim();
                System.Diagnostics.Debug.WriteLine($"Search term: '{search}'");
                System.Diagnostics.Debug.WriteLine($"Page: {_currentPage}, Size: {_pageSize}");

                var response = await _adminService.GetUsersAsync(_currentPage, _pageSize, search);

                if (response != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Response received: {response.Items.Count} items, Total: {response.TotalCount}");
                    _users = response.Items;
                    _totalCount = response.TotalCount;
                    dgUsers.ItemsSource = _users;
                    UpdatePaginationInfo();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Response is NULL - API call failed");
                    MessageBox.Show("Không thể tải danh sách người dùng!\n\nKiểm tra:\n1. Backend có đang chạy?\n2. Bạn đã đăng nhập với quyền admin?\n3. Xem Debug Output để biết chi tiết",
                                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    _users = new List<UserListItem>();
                    dgUsers.ItemsSource = _users;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadData Exception: {ex}");
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                                "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                _users = new List<UserListItem>();
                dgUsers.ItemsSource = _users;
            }
        }

        private void UpdatePaginationInfo()
        {
            if (txtPaginationInfo != null)
            {
                var startItem = (_currentPage - 1) * _pageSize + 1;
                var endItem = Math.Min(_currentPage * _pageSize, _totalCount);
                txtPaginationInfo.Text = $"Hiển thị {startItem}-{endItem} / {_totalCount} người dùng";
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _currentPage = 1;
            LoadData();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            _currentPage = 1;
            LoadData();
        }

        private async void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var user = btn?.Tag as UserListItem ?? dgUsers.SelectedItem as UserListItem;

            if (user == null)
            {
                MessageBox.Show("Vui lòng chọn người dùng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (user.Role.ToLower() != "pending")
            {
                MessageBox.Show("Chỉ có thể duyệt người dùng có trạng thái 'pending'!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Duyệt người dùng:\n{user.FullName} ({user.Email})\n\nChuyển từ 'pending' → 'alumni'?",
                "Xác nhận duyệt", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var response = await _adminService.UpdateUserRoleAsync(user.Id, "alumni");

                    if (response.Success)
                    {
                        MessageBox.Show("Duyệt người dùng thành công!\n\nNgười dùng đã được chuyển thành Alumni.",
                                        "Thành công",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Information);
                        LoadData(); // Reload to refresh the list
                    }
                    else
                    {
                        MessageBox.Show(response.Message ?? "Không thể duyệt người dùng!",
                                        "Lỗi",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
        }

        private async void btnViewDetail_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var user = btn?.Tag as UserListItem ?? dgUsers.SelectedItem as UserListItem;

            if (user == null)
            {
                MessageBox.Show("Vui lòng chọn người dùng!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var detail = await _adminService.GetUserByIdAsync(user.Id);

                if (detail != null)
                {
                    var profileInfo = "";
                    if (detail.Profile != null)
                    {
                        profileInfo = $"\n\n📋 Thông tin hồ sơ:\n" +
                                     $"MSSV: {detail.Profile.StudentId}\n" +
                                     $"Năm tốt nghiệp: {detail.Profile.GraduationYear}\n" +
                                     $"Khoa: {detail.Profile.FacultyName}\n" +
                                     $"Ngành: {detail.Profile.MajorName}";
                    }

                    MessageBox.Show($"👤 {detail.FullName}\n\n" +
                                   $"Email: {detail.Email}\n" +
                                   $"Vai trò: {detail.Role}\n" +
                                   $"Trạng thái: {(detail.IsActive ? "Hoạt động" : "Khóa")}\n" +
                                   $"Email đã xác thực: {(detail.EmailVerified ? "Có" : "Chưa")}\n" +
                                   $"Ngày tạo: {detail.CreatedAt:dd/MM/yyyy HH:mm}\n" +
                                   $"Cập nhật: {detail.UpdatedAt:dd/MM/yyyy HH:mm}" +
                                   profileInfo,
                                   "Chi tiết người dùng",
                                   MessageBoxButton.OK,
                                   MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Không thể tải thông tin chi tiết!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnResetPass_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Tính năng reset mật khẩu đang phát triển.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void btnToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var user = btn?.Tag as UserListItem ?? dgUsers.SelectedItem as UserListItem;
            if (user == null) return;

            var action = user.IsActive ? "khóa" : "kích hoạt";
            var result = MessageBox.Show(
                $"Bạn có chắc chắn muốn {action} tài khoản:\n\n" +
                $"👤 {user.FullName}\n" +
                $"📧 {user.Email}\n" +
                $"🔑 {user.Role}\n\n" +
                $"{(user.IsActive ? "⚠️ Người dùng sẽ không thể đăng nhập sau khi bị khóa!" : "✅ Người dùng sẽ có thể đăng nhập lại!")}",
                $"Xác nhận {action}",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                System.Diagnostics.Debug.WriteLine($"[UserManagement] Updating user {user.Id} status to {!user.IsActive}");
                var response = await _adminService.UpdateUserStatusAsync(user.Id, !user.IsActive);

                if (response != null && response.Success)
                {
                    MessageBox.Show(
                        $"✅ {response.Message}\n\n" +
                        $"Tài khoản '{user.FullName}' đã được {action}.",
                        "Thành công",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    LoadData(); // Reload to update UI
                }
                else
                {
                    MessageBox.Show(
                        response?.Message ?? $"Không thể {action} tài khoản!",
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserManagement] Error updating status: {ex.Message}");
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnPrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                LoadData();
            }
        }

        private void btnNextPage_Click(object sender, RoutedEventArgs e)
        {
            var totalPages = (int)Math.Ceiling((double)_totalCount / _pageSize);
            if (_currentPage < totalPages)
            {
                _currentPage++;
                LoadData();
            }
        }
    }
}