using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Student
{
    public partial class UpCommingEvents : UserControl
    {
        private List<EventDTO> _events;
        private readonly EventService _eventService;

        public UpCommingEvents()
        {
            InitializeComponent();
            _eventService = new EventService();
            _events = new List<EventDTO>();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var response = await _eventService.GetEventsAsync(1, 100);

                if (response != null && response.Items != null)
                {
                    _events = response.Items.Select(e => new EventDTO
                    {
                        EventId = e.Id,
                        Name = e.Title,
                        Description = e.Description,
                        StartDate = e.EventDate,
                        Location = e.Location,
                        IsOnline = e.IsOnline,
                        RegisteredCount = e.RegisteredCount
                    }).ToList();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show("Không thể tải danh sách sự kiện.",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                    _events = new List<EventDTO>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                _events = new List<EventDTO>();
            }
        }

        private void RefreshGrid()
        {
            if (_events == null) _events = new List<EventDTO>();

            var upcoming = _events.Where(e => e.StartDate > DateTime.Now).OrderBy(e => e.StartDate).ToList();
            dgEvents.ItemsSource = upcoming;
            txtEventCount.Text = $"Tổng: {upcoming.Count} sự kiện";
            EmptyState.Visibility = upcoming.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_events == null) return;

            var key = txtSearch.Text?.Trim().ToLower() ?? string.Empty;
            var list = string.IsNullOrEmpty(key)
                ? _events
                : _events.Where(ev =>
                    (ev.Name ?? "").ToLower().Contains(key) ||
                    (ev.Location ?? "").ToLower().Contains(key) ||
                    (ev.Description ?? "").ToLower().Contains(key)).ToList();

            var upcoming = list.Where(ev => ev.StartDate > DateTime.Now).OrderBy(ev => ev.StartDate).ToList();
            dgEvents.ItemsSource = upcoming;
            EmptyState.Visibility = upcoming.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            LoadData();
            RefreshGrid();
        }

        private void btnAddEvent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng thêm sự kiện dành cho Admin.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnViewEvent_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var ev = btn?.Tag as EventDTO ?? (dgEvents.SelectedItem as EventDTO);
            if (ev == null) return;

            var extra = ev.IsOnline ? $"\nLink: {ev.MeetLink}" : "";
            var capacity = ev.MaxParticipants > 0 ? $"\nĐăng ký: {ev.RegisteredCount}/{ev.MaxParticipants}" : "";
            MessageBox.Show($"{ev.Name}\n\nNgày giờ: {ev.StartDate:dd/MM/yyyy HH:mm}\nĐịa điểm: {ev.Location}\n\n{ev.Description}{extra}{capacity}",
                "Chi tiết sự kiện", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void btnRegisterEvent_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var ev = btn?.Tag as EventDTO ?? (dgEvents.SelectedItem as EventDTO);
            if (ev == null) return;

            var isFull = ev.MaxParticipants > 0 && ev.RegisteredCount >= ev.MaxParticipants;
            if (isFull)
            {
                MessageBox.Show("Sự kiện đã đầy!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Đăng ký tham gia:\n{ev.Name}?",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Debug.WriteLine($"[UpCommingEvents] Registering for event {ev.EventId}");
                    var response = await _eventService.RegisterEventAsync((int)ev.EventId);

                    if (response != null && response.Success)
                    {
                        MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show(response?.Message ?? "Đăng ký thất bại.",
                                        "Lỗi",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[UpCommingEvents] Error registering: {ex.Message}");
                    MessageBox.Show($"Lỗi: {ex.Message}",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
        }
    }
}