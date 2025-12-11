using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class StudentList : UserControl
    {
        List<AlumniListItem> _listSV;
        private readonly AlumniService _alumniService;

        public StudentList()
        {
            InitializeComponent();
            _alumniService = new AlumniService();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                Debug.WriteLine("[StudentList] Loading alumni list...");
                var response = await _alumniService.GetAlumniListAsync(1, 1000); // Load all

                if (response != null && response.Items != null)
                {
                    _listSV = response.Items;
                    RefreshGrid(_listSV);
                    Debug.WriteLine($"[StudentList] Loaded {response.Items.Count} alumni");
                }
                else
                {
                    MessageBox.Show("Không thể tải danh sách sinh viên.",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                    _listSV = new List<AlumniListItem>();
                }
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"[StudentList] Error: {ex.Message}");
                MessageBox.Show($"Lỗi kết nối: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                _listSV = new List<AlumniListItem>();
            }
        }

        private void RefreshGrid(List<AlumniListItem> data)
        {
            dgSinhVien.ItemsSource = null;
            dgSinhVien.ItemsSource = data;
            if (txtTotal != null) txtTotal.Text = data.Count.ToString();
        }

        private void dgSinhVien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var sv = dgSinhVien.SelectedItem as AlumniListItem;
            if (sv != null)
            {
                txtMaSV.Text = sv.StudentId;
                txtHoTen.Text = sv.FullName;
                txtEmail.Text = ""; // Not available in public list
                txtBio.Text = ""; // Not available in public list

                txtFaculty.Text = sv.FacultyName;
                txtNganh.Text = sv.MajorName;
                txtNamTotNghiep.Text = sv.GraduationYear.ToString();

                txtCongTy.Text = sv.Company ?? "";
                txtViTri.Text = sv.CurrentPosition ?? "";
                txtIndustry.Text = ""; // Not in PHASE 6 API

                txtCity.Text = sv.City ?? "";
                txtCountry.Text = sv.Country ?? "";
                txtLinkedIn.Text = ""; // Not in public list
                txtFacebook.Text = ""; // Not in public list
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string k = txtSearch.Text.ToLower().Trim();
            if (string.IsNullOrEmpty(k)) { RefreshGrid(_listSV); return; }

            var result = _listSV.Where(sv =>
                (sv.FullName?.ToLower().Contains(k) ?? false) ||
                (sv.StudentId?.ToLower().Contains(k) ?? false) ||
                (sv.Company?.ToLower().Contains(k) ?? false)
            ).ToList();
            RefreshGrid(result);
        }

        private async void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("⚠️ Tính năng chỉnh sửa alumni chỉ khả dụng qua hồ sơ cá nhân.\n\n" +
                            "Alumni có thể tự cập nhật hồ sơ của họ.",
                            "Thông báo",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddStudentWindow win = new AddStudentWindow();
            if (win.ShowDialog() == true) { LoadData(); }
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("⚠️ Tính năng xóa alumni hiện không khả dụng.\n\n" +
                            "Liên hệ admin hệ thống nếu cần hỗ trợ.",
                            "Thông báo",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e) => LoadData();
    }
}