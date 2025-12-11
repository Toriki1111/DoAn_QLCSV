using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Services;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class BatchManagement : UserControl
    {
        private readonly AdminService _adminService;
        private List<BatchResponse> _batches;

        public BatchManagement()
        {
            InitializeComponent();
            _adminService = new AdminService();
            _batches = new List<BatchResponse>();
            LoadBatches();
        }

        private async void LoadBatches(int? graduationYear = null)
        {
            var batches = await _adminService.GetBatchesAsync(graduationYear);
            if (batches != null)
            {
                _batches = batches;
                dgBatches.ItemsSource = _batches;
            }
            else
            {
                MessageBox.Show("Không thể tải danh sách khóa!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void btnAddBatch_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new BatchForm();
            if (dialog.ShowDialog() == true)
            {
                var request = new CreateBatchRequest
                {
                    Name = dialog.BatchName,
                    GraduationYear = dialog.GraduationYear,
                    StartYear = dialog.StartYear,
                    Description = dialog.Description
                };

                var result = await _adminService.CreateBatchAsync(request);
                if (result != null)
                {
                    MessageBox.Show($"Tạo khóa thành công!\nKhóa: {result.Name}\nNăm tốt nghiệp: {result.GraduationYear}",
                        "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadBatches();
                }
                else
                {
                    MessageBox.Show("Tạo khóa thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtFilterYear.Text, out int year))
            {
                LoadBatches(year);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập năm hợp lệ!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            txtFilterYear.Text = "";
            LoadBatches();
        }

        private void btnEditBatch_Click(object sender, RoutedEventArgs e)
        {
            var selectedBatch = dgBatches.SelectedItem as BatchResponse;
            if (selectedBatch == null)
            {
                MessageBox.Show("Vui lòng chọn khóa cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new BatchForm(selectedBatch.Name, selectedBatch.GraduationYear, selectedBatch.StartYear, selectedBatch.Description ?? "");
            if (dialog.ShowDialog() == true)
            {
                UpdateBatch(selectedBatch.Id, dialog.BatchName, dialog.GraduationYear, dialog.StartYear, dialog.Description);
            }
        }

        private async void UpdateBatch(int id, string name, int graduationYear, int? startYear, string description)
        {
            var request = new CreateBatchRequest
            {
                Name = name,
                GraduationYear = graduationYear,
                StartYear = startYear,
                Description = description
            };

            var result = await _adminService.UpdateBatchAsync(id, request);
            if (result != null)
            {
                MessageBox.Show("Cập nhật khóa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadBatches();
            }
            else
            {
                MessageBox.Show("Cập nhật khóa thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void btnDelBatch_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var selectedBatch = button?.DataContext as BatchResponse;
            if (selectedBatch == null) return;

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa khóa '{selectedBatch.Name}'?",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _adminService.DeleteBatchAsync(selectedBatch.Id);
                if (success)
                {
                    MessageBox.Show("Xóa khóa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadBatches();
                }
                else
                {
                    MessageBox.Show("Xóa khóa thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}