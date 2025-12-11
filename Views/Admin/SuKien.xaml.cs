using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class SuKien : UserControl
    {
        private List<EventListItem> _listEvents;
        private readonly EventService _eventService;
        private int _currentPage = 1;
        private int _pageSize = 100;

        public SuKien()
        {
            InitializeComponent();
            _eventService = new EventService();
            _listEvents = new List<EventListItem>();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                Debug.WriteLine("[SuKien] Loading events from API...");
                var response = await _eventService.GetEventsAsync(_currentPage, _pageSize);

                if (response != null && response.Items != null)
                {
                    _listEvents = response.Items;
                    RefreshGrid(_listEvents);
                    Debug.WriteLine($"[SuKien] Loaded {response.Items.Count} events (Total: {response.TotalCount})");
                }
                else
                {
                    Debug.WriteLine("[SuKien] No events returned from API");
                    _listEvents = new List<EventListItem>();
                    RefreshGrid(_listEvents);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[SuKien] Error loading events: {ex.Message}");
                MessageBox.Show($"Lỗi tải danh sách sự kiện: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                _listEvents = new List<EventListItem>();
                RefreshGrid(_listEvents);
            }
        }

        private void RefreshGrid(List<EventListItem> data)
        {
            dgEvents.ItemsSource = null;
            dgEvents.ItemsSource = data;
            if (txtTotal != null) txtTotal.Text = data.Count.ToString();
        }

        private void dgEvents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedEvent = dgEvents.SelectedItem as EventListItem;
            if (selectedEvent != null)
            {
                txtEventID.Text = selectedEvent.Id.ToString();
                txtTenSuKien.Text = selectedEvent.Title;
                dpStartDate.SelectedDate = selectedEvent.EventDate.ToLocalTime().Date;
                txtTime.Text = selectedEvent.EventDate.ToLocalTime().ToString("HH:mm");
                txtLocation.Text = selectedEvent.Location ?? (selectedEvent.IsOnline ? "Online" : "");
                txtDescription.Text = selectedEvent.Description;
            }
            else
            {
                ClearForm();
            }
        }

        private void ClearForm()
        {
            txtEventID.Text = "";
            txtTenSuKien.Text = "";
            dpStartDate.SelectedDate = null;
            txtTime.Text = "";
            txtLocation.Text = "";
            txtDescription.Text = "";
        }

        private async void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            try
            {
                var response = await _eventService.GetEventsAsync(_currentPage, _pageSize, keyword);
                if (response != null && response.Items != null)
                {
                    _listEvents = response.Items;
                    RefreshGrid(_listEvents);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[SuKien] Search error: {ex.Message}");
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var form = new EventFormWindow();
            if (form.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private async void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selectedEvent = dgEvents.SelectedItem as EventListItem;
            if (selectedEvent == null)
            {
                MessageBox.Show("Vui lòng chọn sự kiện cần sửa.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var fullEvent = await _eventService.GetEventByIdAsync(selectedEvent.Id);
                if (fullEvent != null)
                {
                    var form = new EventFormWindow(fullEvent);
                    if (form.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải thông tin sự kiện: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedEvent = dgEvents.SelectedItem as EventListItem;
            if (selectedEvent == null)
            {
                MessageBox.Show("Vui lòng chọn sự kiện cần xóa.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sự kiện '{selectedEvent.Title}'?",
                                         "Xác nhận xóa",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _eventService.DeleteEventAsync(selectedEvent.Id);
                    MessageBox.Show("Đã xóa sự kiện thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa sự kiện: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            dgEvents.SelectedItem = null;
            ClearForm();
            LoadData();
        }
    }
}