using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Student
{
    public partial class StudentProfile : UserControl
    {
        private AlumniProfileResponse? _currentProfile;
        private bool _isEditMode = false;
        private readonly AlumniService _alumniService;

        public StudentProfile()
        {
            InitializeComponent();
            _alumniService = new AlumniService();
            this.Loaded += StudentProfile_Loaded;
        }

        private void StudentProfile_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProfileData();
            ToggleEditMode(false);
        }

        private async void LoadProfileData()
        {
            try
            {
                Debug.WriteLine("[StudentProfile] Loading alumni profile...");
                Debug.WriteLine($"[StudentProfile] Token: {BaseApiService.GetAuthToken()}");

                var profile = await _alumniService.GetMyProfileAsync();

                if (profile != null)
                {
                    _currentProfile = profile;
                    BindProfileToUI(_currentProfile);
                    Debug.WriteLine($"[StudentProfile] Loaded profile for: {profile.StudentId}");
                }
                else
                {
                    Debug.WriteLine("[StudentProfile] GetMyProfileAsync returned null!");
                    Debug.WriteLine("[StudentProfile] Check Debug Output window for API details");

                    MessageBox.Show("Không thể tải thông tin hồ sơ.\n\n" +
                                    "📋 Kiểm tra Debug Output để xem chi tiết lỗi API\n\n" +
                                    "Vui lòng đảm bảo:\n" +
                                    "- Đã đăng nhập với role 'alumni'\n" +
                                    "- Tài khoản đã được admin phê duyệt\n" +
                                    "- Đã hoàn thành hồ sơ (Complete Profile)\n" +
                                    "- Backend API đang chạy tại " + ApiConfig.BaseUrl,
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[StudentProfile] Exception: {ex.GetType().Name}");
                Debug.WriteLine($"[StudentProfile] Message: {ex.Message}");
                Debug.WriteLine($"[StudentProfile] StackTrace: {ex.StackTrace}");

                MessageBox.Show($"❌ Lỗi kết nối: {ex.Message}\n\n" +
                                $"Kiểm tra:\n" +
                                $"- Backend API đang chạy tại {ApiConfig.BaseUrl}\n" +
                                $"- Token đã được lưu sau khi login\n" +
                                $"- Xem Debug Output để biết chi tiết",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void BindProfileToUI(AlumniProfileResponse profile)
        {
            txtMSSV.Text = profile.StudentId;
            txtHoTen.Text = profile.FullName;
            txtEmail.Text = profile.Email;

            txtFaculty.Text = profile.FacultyName;
            txtMajor.Text = profile.MajorName;
            txtGradYear.Text = profile.GraduationYear.ToString();

            txtCompany.Text = profile.Company ?? "";
            txtPosition.Text = profile.CurrentPosition ?? "";
            txtIndustry.Text = profile.CompanyIndustry ?? "";
            txtCity.Text = profile.City ?? "";
            txtCountry.Text = profile.Country ?? "";

            txtLinkedIn.Text = profile.LinkedinUrl ?? "";
            txtFacebook.Text = profile.FacebookUrl ?? "";
            txtBio.Text = profile.Bio ?? "";

            chkIsPublic.IsChecked = profile.IsPublic;

            Debug.WriteLine($"[StudentProfile] Bound profile - IsPublic: {profile.IsPublic}");
        }

        private void ToggleEditMode(bool isEditable)
        {
            _isEditMode = isEditable;

            txtMSSV.IsReadOnly = true;
            txtHoTen.IsReadOnly = true;
            txtFaculty.IsReadOnly = true;
            txtMajor.IsReadOnly = true;
            txtGradYear.IsReadOnly = true;
            txtEmail.IsReadOnly = true;

            txtCompany.IsReadOnly = !isEditable;
            txtPosition.IsReadOnly = !isEditable;
            txtIndustry.IsReadOnly = !isEditable;
            txtCity.IsReadOnly = !isEditable;
            txtCountry.IsReadOnly = !isEditable;
            txtLinkedIn.IsReadOnly = !isEditable;
            txtFacebook.IsReadOnly = !isEditable;
            txtBio.IsReadOnly = !isEditable;

            btnEdit.Visibility = isEditable ? Visibility.Collapsed : Visibility.Visible;
            btnSave.Visibility = isEditable ? Visibility.Visible : Visibility.Collapsed;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            ToggleEditMode(true);
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_currentProfile == null)
            {
                MessageBox.Show("Không có thông tin hồ sơ để cập nhật.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var updateRequest = new UpdateAlumniProfileRequest
            {
                CurrentPosition = string.IsNullOrWhiteSpace(txtPosition.Text) ? null : txtPosition.Text,
                Company = string.IsNullOrWhiteSpace(txtCompany.Text) ? null : txtCompany.Text,
                CompanyIndustry = string.IsNullOrWhiteSpace(txtIndustry.Text) ? null : txtIndustry.Text,
                City = string.IsNullOrWhiteSpace(txtCity.Text) ? null : txtCity.Text,
                Country = string.IsNullOrWhiteSpace(txtCountry.Text) ? null : txtCountry.Text,
                Bio = string.IsNullOrWhiteSpace(txtBio.Text) ? null : txtBio.Text,
                LinkedinUrl = string.IsNullOrWhiteSpace(txtLinkedIn.Text) ? null : txtLinkedIn.Text,
                FacebookUrl = string.IsNullOrWhiteSpace(txtFacebook.Text) ? null : txtFacebook.Text
            };

            try
            {
                Debug.WriteLine("[StudentProfile] Updating profile...");
                var updatedProfile = await _alumniService.UpdateMyProfileAsync(updateRequest);

                if (updatedProfile != null)
                {
                    MessageBox.Show("✅ Cập nhật hồ sơ thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    _currentProfile = updatedProfile;
                    BindProfileToUI(_currentProfile);
                    ToggleEditMode(false);
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Vui lòng thử lại.",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[StudentProfile] Error updating profile: {ex.Message}");
                MessageBox.Show($"Lỗi: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private async void chkIsPublic_Changed(object sender, RoutedEventArgs e)
        {
            if (_currentProfile == null || !chkIsPublic.IsLoaded)
                return;

            bool isPublic = chkIsPublic.IsChecked ?? false;

            try
            {
                Debug.WriteLine($"[StudentProfile] Toggling privacy to: {isPublic}");
                var response = await _alumniService.TogglePrivacyAsync(isPublic);

                if (response != null && response.Success)
                {
                    _currentProfile.IsPublic = response.IsPublic;
                    MessageBox.Show($"✅ {response.Message}\n\nHồ sơ của bạn " +
                                    (response.IsPublic ? "hiện đã công khai" : "giờ đã ẩn"),
                                    "Thông báo",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                    Debug.WriteLine($"[StudentProfile] Privacy updated to: {response.IsPublic}");
                }
                else
                {
                    chkIsPublic.IsChecked = !isPublic;
                    MessageBox.Show("Không thể cập nhật quyền riêng tư. Vui lòng thử lại.",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[StudentProfile] Error toggling privacy: {ex.Message}");
                chkIsPublic.IsChecked = !isPublic; // Revert
                MessageBox.Show($"Lỗi: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
}
