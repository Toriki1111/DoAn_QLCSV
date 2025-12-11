using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using DoAn_QLCSV.Models;
using DoAn_QLCSV.Services;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class EventFormWindow : Window
    {
        private readonly EventService _eventService;
        private readonly EventResponse _existingEvent;
        private readonly bool _isEditMode;

        public EventFormWindow()
        {
            InitializeComponent();
            _eventService = new EventService();
            _isEditMode = false;
            Title = "Tạo Sự Kiện Mới";
            dpEventDate.SelectedDate = DateTime.Now.AddDays(7);
        }

        public EventFormWindow(EventResponse eventToEdit)
        {
            InitializeComponent();
            _eventService = new EventService();
            _existingEvent = eventToEdit;
            _isEditMode = true;
            Title = "Chỉnh Sửa Sự Kiện";
            LoadEventData();
        }

        private void LoadEventData()
        {
            if (_existingEvent == null) return;

            txtTitle.Text = _existingEvent.Title;
            txtDescription.Text = _existingEvent.Description;

            var localDate = _existingEvent.EventDate.ToLocalTime();
            dpEventDate.SelectedDate = localDate.Date;
            txtEventTime.Text = localDate.ToString("HH:mm");

            chkIsOnline.IsChecked = _existingEvent.IsOnline;

            if (_existingEvent.IsOnline)
            {
                txtMeetLink.Text = _existingEvent.MeetLink;
            }
            else
            {
                txtLocation.Text = _existingEvent.Location;
            }

            txtMaxParticipants.Text = _existingEvent.MaxParticipants.ToString();
            txtThumbnailUrl.Text = _existingEvent.ThumbnailUrl ?? "";
        }

        private void chkIsOnline_Changed(object sender, RoutedEventArgs e)
        {
            bool isOnline = chkIsOnline.IsChecked == true;
            pnlLocation.Visibility = isOnline ? Visibility.Collapsed : Visibility.Visible;
            pnlMeetLink.Visibility = isOnline ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Vui lòng nhập tiêu đề sự kiện.", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTitle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả sự kiện.", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDescription.Focus();
                return;
            }

            if (!dpEventDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Vui lòng chọn ngày sự kiện.", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                dpEventDate.Focus();
                return;
            }

            bool isOnline = chkIsOnline.IsChecked == true;

            if (isOnline && string.IsNullOrWhiteSpace(txtMeetLink.Text))
            {
                MessageBox.Show("Vui lòng nhập link họp cho sự kiện trực tuyến.", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMeetLink.Focus();
                return;
            }

            if (!isOnline && string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Vui lòng nhập địa điểm cho sự kiện.", "Thiếu thông tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLocation.Focus();
                return;
            }

            DateTime eventDate;
            try
            {
                var dateValue = dpEventDate.SelectedDate.Value;
                var timeValue = DateTime.ParseExact(txtEventTime.Text, "HH:mm", CultureInfo.InvariantCulture);
                eventDate = new DateTime(dateValue.Year, dateValue.Month, dateValue.Day,
                    timeValue.Hour, timeValue.Minute, 0, DateTimeKind.Local);
            }
            catch
            {
                MessageBox.Show("Định dạng giờ không hợp lệ. Vui lòng nhập theo định dạng HH:mm (ví dụ: 09:00)",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                txtEventTime.Focus();
                return;
            }

            if (!int.TryParse(txtMaxParticipants.Text, out int maxParticipants))
            {
                maxParticipants = 0;
            }

            try
            {
                btnSave.IsEnabled = false;
                btnSave.Content = "Đang lưu...";

                if (_isEditMode)
                {
                    var updateRequest = new UpdateEventRequest
                    {
                        Title = txtTitle.Text.Trim(),
                        Description = txtDescription.Text.Trim(),
                        EventDate = eventDate.ToUniversalTime(),
                        IsOnline = isOnline,
                        Location = isOnline ? null : txtLocation.Text.Trim(),
                        MeetLink = isOnline ? txtMeetLink.Text.Trim() : null,
                        MaxParticipants = maxParticipants,
                        ThumbnailUrl = string.IsNullOrWhiteSpace(txtThumbnailUrl.Text) ? null : txtThumbnailUrl.Text.Trim()
                    };

                    Debug.WriteLine($"[EventForm] Updating event {_existingEvent.Id}...");
                    var result = await _eventService.UpdateEventAsync(_existingEvent.Id, updateRequest);

                    if (result != null)
                    {
                        MessageBox.Show("Cập nhật sự kiện thành công!", "Thành công",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Không thể cập nhật sự kiện. Vui lòng thử lại.", "Lỗi",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    var createRequest = new CreateEventRequest
                    {
                        Title = txtTitle.Text.Trim(),
                        Description = txtDescription.Text.Trim(),
                        EventDate = eventDate.ToUniversalTime(),
                        IsOnline = isOnline,
                        Location = isOnline ? null : txtLocation.Text.Trim(),
                        MeetLink = isOnline ? txtMeetLink.Text.Trim() : null,
                        MaxParticipants = maxParticipants,
                        ThumbnailUrl = string.IsNullOrWhiteSpace(txtThumbnailUrl.Text) ? null : txtThumbnailUrl.Text.Trim()
                    };

                    Debug.WriteLine($"[EventForm] Creating event: {createRequest.Title}, IsOnline={createRequest.IsOnline}");
                    var result = await _eventService.CreateEventAsync(createRequest);

                    if (result != null)
                    {
                        MessageBox.Show("Tạo sự kiện thành công!", "Thành công",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Không thể tạo sự kiện. Vui lòng thử lại.", "Lỗi",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EventForm] Error: {ex.Message}");
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                btnSave.IsEnabled = true;
                btnSave.Content = "Lưu";
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void txtThumbnailUrl_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }
    }
}
