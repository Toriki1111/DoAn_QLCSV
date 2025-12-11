using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Authentication
{
    public partial class CompleteProfileWindow : Window
    {
        private readonly AuthService _authService;
        private readonly AdminService _adminService;
        private List<FacultyResponse> _faculties;
        private List<MajorResponse> _allMajors;

        public CompleteProfileWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
            _adminService = new AdminService();
            _faculties = new List<FacultyResponse>();
            _allMajors = new List<MajorResponse>();

            LoadFaculties();
        }

        private async void LoadFaculties()
        {
            try
            {
                var faculties = await _adminService.GetFacultiesAsync();
                if (faculties != null && faculties.Any())
                {
                    _faculties = faculties;
                    cboFaculty.ItemsSource = _faculties;
                }
                else
                {
                    MessageBox.Show("Không thể tải danh sách khoa!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách khoa: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void cboFaculty_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cboFaculty.SelectedValue == null)
            {
                cboMajor.ItemsSource = null;
                return;
            }

            try
            {
                int facultyId = (int)cboFaculty.SelectedValue;
                var majors = await _adminService.GetMajorsByFacultyAsync(facultyId);

                if (majors != null && majors.Any())
                {
                    _allMajors = majors;
                    cboMajor.ItemsSource = _allMajors;
                }
                else
                {
                    cboMajor.ItemsSource = null;
                    MessageBox.Show("Khoa này chưa có ngành nào!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách ngành: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            string studentId = txtStudentId.Text.Trim();
            string graduationYearText = txtGraduationYear.Text.Trim();

            if (string.IsNullOrEmpty(studentId))
            {
                MessageBox.Show("Vui lòng nhập mã số sinh viên!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(graduationYearText) || !int.TryParse(graduationYearText, out int graduationYear))
            {
                MessageBox.Show("Vui lòng nhập năm tốt nghiệp hợp lệ (VD: 2023)!", "Sai định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (graduationYear < 1900 || graduationYear > 2100)
            {
                MessageBox.Show("Năm tốt nghiệp không hợp lệ!", "Sai định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cboFaculty.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khoa!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cboMajor.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn ngành!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var request = new CompleteProfileRequest
            {
                StudentId = studentId,
                GraduationYear = graduationYear,
                FacultyId = (int)cboFaculty.SelectedValue,
                MajorId = (int)cboMajor.SelectedValue
            };

            try
            {
                btnSubmit.IsEnabled = false;
                btnSubmit.Content = "Đang xử lý...";

                var response = await _authService.CompleteProfileAsync(request);

                if (response.Success)
                {
                    MessageBox.Show(response.Message ?? "Hoàn thiện hồ sơ thành công!\n\nHồ sơ của bạn đang chờ admin phê duyệt.",
                                    "Thành công",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(response.Message ?? "Không thể hoàn thiện hồ sơ!",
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
                btnSubmit.IsEnabled = true;
                btnSubmit.Content = "✓ Hoàn thiện hồ sơ";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
