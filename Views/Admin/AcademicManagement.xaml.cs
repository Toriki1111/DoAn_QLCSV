using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Services;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class AcademicManagement : UserControl
    {
        private readonly AdminService _adminService;
        private List<FacultyResponse> _faculties;
        private List<MajorResponse> _majors;

        public AcademicManagement()
        {
            InitializeComponent();
            _adminService = new AdminService();
            _faculties = new List<FacultyResponse>();
            _majors = new List<MajorResponse>();
            LoadFaculties();
        }

        private async void LoadFaculties()
        {
            var faculties = await _adminService.GetFacultiesAsync();
            if (faculties != null)
            {
                _faculties = faculties;
                dgFaculties.ItemsSource = _faculties;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách khoa!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LoadMajorsByFaculty(int facultyId)
        {
            var majors = await _adminService.GetMajorsByFacultyAsync(facultyId);
            if (majors != null)
            {
                _majors = majors;
                dgMajors.ItemsSource = _majors;
            }
            else
            {
                dgMajors.ItemsSource = null;
            }
        }

        private void dgFaculties_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedFaculty = dgFaculties.SelectedItem as FacultyResponse;
            if (selectedFaculty != null)
            {
                LoadMajorsByFaculty(selectedFaculty.Id);
            }
            else
            {
                dgMajors.ItemsSource = null;
            }
        }

        private async void btnAddFaculty_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new FacultyForm();
            if (dialog.ShowDialog() == true)
            {
                var request = new CreateFacultyRequest
                {
                    Name = dialog.FacultyName,
                    ShortName = dialog.ShortName,
                    Description = dialog.Description
                };

                var result = await _adminService.CreateFacultyAsync(request);
                if (result != null)
                {
                    MessageBox.Show("Tạo khoa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadFaculties();
                }
                else
                {
                    MessageBox.Show("Tạo khoa thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnEditFaculty_Click(object sender, RoutedEventArgs e)
        {
            var selectedFaculty = dgFaculties.SelectedItem as FacultyResponse;
            if (selectedFaculty == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new FacultyForm(selectedFaculty.Name, selectedFaculty.ShortName ?? "", selectedFaculty.Description ?? "");
            if (dialog.ShowDialog() == true)
            {
                UpdateFaculty(selectedFaculty.Id, dialog.FacultyName, dialog.ShortName, dialog.Description);
            }
        }

        private async void UpdateFaculty(int id, string name, string shortName, string description)
        {
            var request = new CreateFacultyRequest
            {
                Name = name,
                ShortName = shortName,
                Description = description
            };

            var result = await _adminService.UpdateFacultyAsync(id, request);
            if (result != null)
            {
                MessageBox.Show("Cập nhật khoa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadFaculties();
            }
            else
            {
                MessageBox.Show("Cập nhật khoa thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void btnDelFaculty_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var selectedFaculty = button?.DataContext as FacultyResponse;
            if (selectedFaculty == null) return;

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa khoa '{selectedFaculty.Name}'?\n\nLưu ý: Các ngành thuộc khoa này cũng sẽ bị ảnh hưởng.",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _adminService.DeleteFacultyAsync(selectedFaculty.Id);
                if (success)
                {
                    MessageBox.Show("Xóa khoa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadFaculties();
                }
                else
                {
                    MessageBox.Show("Xóa khoa thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void btnAddMajor_Click(object sender, RoutedEventArgs e)
        {
            var selectedFaculty = dgFaculties.SelectedItem as FacultyResponse;
            if (selectedFaculty == null)
            {
                MessageBox.Show("Vui lòng chọn khoa trước!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new MajorForm(selectedFaculty.Name);
            if (dialog.ShowDialog() == true)
            {
                var request = new CreateMajorRequest
                {
                    Name = dialog.MajorName,
                    FacultyId = selectedFaculty.Id,
                    Code = dialog.Code
                };

                var result = await _adminService.CreateMajorAsync(request);
                if (result != null)
                {
                    MessageBox.Show($"Tạo ngành thành công!\nNgành: {result.Name}\nKhoa: {result.FacultyName}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadMajorsByFaculty(selectedFaculty.Id);
                }
                else
                {
                    MessageBox.Show("Tạo ngành thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnEditMajor_Click(object sender, RoutedEventArgs e)
        {
            var selectedMajor = dgMajors.SelectedItem as MajorResponse;
            if (selectedMajor == null)
            {
                MessageBox.Show("Vui lòng chọn ngành cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new MajorForm(selectedMajor.FacultyName, true, selectedMajor.Name, selectedMajor.Code ?? "");
            if (dialog.ShowDialog() == true)
            {
                UpdateMajor(selectedMajor.Id, selectedMajor.FacultyId, dialog.MajorName, dialog.Code);
            }
        }

        private async void UpdateMajor(int id, int facultyId, string name, string code)
        {
            var request = new CreateMajorRequest
            {
                Name = name,
                FacultyId = facultyId,
                Code = code
            };

            var result = await _adminService.UpdateMajorAsync(id, request);
            if (result != null)
            {
                MessageBox.Show("Cập nhật ngành thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadMajorsByFaculty(facultyId);
            }
            else
            {
                MessageBox.Show("Cập nhật ngành thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void btnDelMajor_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var selectedMajor = button?.DataContext as MajorResponse;
            if (selectedMajor == null) return;

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa ngành '{selectedMajor.Name}'?",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _adminService.DeleteMajorAsync(selectedMajor.Id);
                if (success)
                {
                    MessageBox.Show("Xóa ngành thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadMajorsByFaculty(selectedMajor.FacultyId);
                }
                else
                {
                    MessageBox.Show("Xóa ngành thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
