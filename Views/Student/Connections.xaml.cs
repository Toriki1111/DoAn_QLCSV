using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Student
{
    public partial class Connections : UserControl
    {
        private List<AlumniListItem> _allContacts;
        private readonly AlumniService _alumniService;
        private int _currentPage = 1;
        private int _pageSize = 100; // Load large page for filtering

        public Connections()
        {
            InitializeComponent();
            _alumniService = new AlumniService();
            LoadContacts();
        }

        private async void LoadContacts()
        {
            try
            {
                Debug.WriteLine("[Connections] Loading alumni list...");
                var response = await _alumniService.GetAlumniListAsync(_currentPage, _pageSize);

                if (response != null && response.Items != null)
                {
                    _allContacts = response.Items;
                    RefreshGrid(_allContacts);
                    Debug.WriteLine($"[Connections] Loaded {response.Items.Count} alumni (Total: {response.TotalCount})");
                }
                else
                {
                    MessageBox.Show("Không thể tải danh sách alumni.\n\n" +
                                    "Đảm bảo có ít nhất một alumni đã đặt hồ sơ là công khai.",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    _allContacts = new List<AlumniListItem>();
                    RefreshGrid(_allContacts);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Connections] Error loading alumni: {ex.Message}");
                MessageBox.Show($"Lỗi kết nối: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                _allContacts = new List<AlumniListItem>();
                RefreshGrid(_allContacts);
            }
        }

        private void RefreshGrid(IEnumerable<AlumniListItem> contacts)
        {
            var results = contacts?.ToList() ?? new List<AlumniListItem>();
            dgResults.ItemsSource = results;

            if (EmptyState != null)
                EmptyState.Visibility = results.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var q = (txtSearch.Text ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(q))
            {
                RefreshGrid(_allContacts);
                return;
            }

            
            var filtered = _allContacts.Where(c =>
                (!string.IsNullOrEmpty(c.FullName) && c.FullName.ToLowerInvariant().Contains(q)) ||
                (!string.IsNullOrEmpty(c.StudentId) && c.StudentId.ToLowerInvariant().Contains(q)) ||
                (!string.IsNullOrEmpty(c.MajorName) && c.MajorName.ToLowerInvariant().Contains(q)) ||
                (!string.IsNullOrEmpty(c.Company) && c.Company.ToLowerInvariant().Contains(q)) ||
                (!string.IsNullOrEmpty(c.City) && c.City.ToLowerInvariant().Contains(q))
            );

            RefreshGrid(filtered);
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            LoadContacts(); // Re-fetch API
        }
    }
}
