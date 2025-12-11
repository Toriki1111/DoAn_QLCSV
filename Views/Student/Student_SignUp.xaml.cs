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
    public partial class Student_SignUp : Window
    {
        private List<MyEventRegistration> _registrations;
        private List<MyEventRegistration> _allRegistrations;
        private readonly EventService _eventService;

        public Student_SignUp()
        {
            InitializeComponent();
            _eventService = new EventService();
            _registrations = new List<MyEventRegistration>();
            _allRegistrations = new List<MyEventRegistration>();
            LoadRegistrations();
        }

        private async void LoadRegistrations()
        {
            try
            {
                Debug.WriteLine("[Student_SignUp] Loading my event registrations...");
                var result = await _eventService.GetMyEventRegistrationsAsync();

                if (result != null)
                {
                    _allRegistrations = result;
                    _registrations = _allRegistrations.ToList();
                    RefreshGrid(_registrations);
                    Debug.WriteLine($"[Student_SignUp] ✅ Loaded {result.Count} registrations");
                }
                else
                {
                    Debug.WriteLine("[Student_SignUp] No registrations found");
                    _allRegistrations = new List<MyEventRegistration>();
                    _registrations = new List<MyEventRegistration>();
                    RefreshGrid(_registrations);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Student_SignUp] Error loading registrations: {ex.Message}");
                MessageBox.Show($"Lỗi tải danh sách đăng ký: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                _allRegistrations = new List<MyEventRegistration>();
                _registrations = new List<MyEventRegistration>();
                RefreshGrid(_registrations);
            }
        }

        private void RefreshGrid(IEnumerable<MyEventRegistration> list)
        {
            var items = list?.OrderBy(e => e.EventDate).ToList() ?? new List<MyEventRegistration>();
            dgRegistrations.ItemsSource = items;
            EmptyState.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            txtCount.Text = $"Tổng: {items.Count} đăng ký";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var q = (txtSearch.Text ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(q))
            {
                RefreshGrid(_registrations);
                return;
            }

            var filtered = _registrations.Where(ev =>
                (!string.IsNullOrEmpty(ev.EventTitle) && ev.EventTitle.ToLowerInvariant().Contains(q)) ||
                (!string.IsNullOrEmpty(ev.Location) && ev.Location.ToLowerInvariant().Contains(q)) ||
                ev.EventId.ToString().Contains(q)
            );

            RefreshGrid(filtered);
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            LoadRegistrations();
            RefreshGrid(_registrations);
        }

        private async void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var ev = btn?.Tag as MyEventRegistration ?? dgRegistrations.SelectedItem as MyEventRegistration;
            if (ev == null) return;

            var canCancel = ev.EventDate > DateTime.Now;
            if (!canCancel)
            {
                MessageBox.Show("Sự kiện đã bắt đầu/đã kết thúc, không thể hủy.", "Không thể hủy", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn hủy đăng ký sự kiện '{ev.EventTitle}'?\nNgày: {ev.EventDate:dd/MM/yyyy HH:mm}", "Xác nhận hủy", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                Debug.WriteLine($"[Student_SignUp] Canceling registration for event {ev.EventId}");
                var response = await _eventService.CancelEventRegistrationAsync(ev.EventId);

                if (response != null && response.Success)
                {
                    MessageBox.Show("Hủy đăng ký thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadRegistrations();
                }
                else
                {
                    MessageBox.Show(response?.Message ?? "Hủy đăng ký thất bại.",
                                    "Lỗi",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Student_SignUp] Error canceling registration: {ex.Message}");
                MessageBox.Show($"Lỗi: {ex.Message}",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void btnView_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var ev = btn?.Tag as MyEventRegistration ?? dgRegistrations.SelectedItem as MyEventRegistration;
            if (ev == null) return;

            var locationInfo = ev.IsOnline ? $"Online: {ev.MeetLink}" : $"Địa điểm: {ev.Location}";
            MessageBox.Show($"{ev.EventTitle}\n\nNgày giờ: {ev.EventDate:dd/MM/yyyy HH:mm}\n{locationInfo}\nTrạng thái: {ev.Status}\nĐăng ký lúc: {ev.RegisteredAt:dd/MM/yyyy HH:mm}",
                "Chi tiết đăng ký sự kiện", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}