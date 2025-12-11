using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class BatchForm : Window
    {
        public string BatchName => txtBatchName.Text.Trim();
        public int GraduationYear => int.TryParse(txtGraduationYear.Text, out int year) ? year : 0;
        public int? StartYear => int.TryParse(txtStartYear.Text, out int year) ? year : (int?)null;
        public string Description => txtDescription.Text.Trim();
        public bool IsEditMode { get; private set; }
        private string _originalName;
        private int _originalYear;
        private int? _originalStartYear;
        private string _originalDescription;

        public BatchForm(string name = "", int graduationYear = 0, int? startYear = null, string description = "")
        {
            InitializeComponent();

            IsEditMode = !string.IsNullOrEmpty(name);
            txtTitle.Text = IsEditMode ? "📝 Sửa Thông Tin Khóa" : "➕ Thêm Khóa Mới";
            btnSave.Content = IsEditMode ? "💾 Cập nhật" : "💾 Lưu";

            if (IsEditMode)
            {
                txtBatchName.Text = name;
                txtGraduationYear.Text = graduationYear.ToString();
                if (startYear.HasValue)
                    txtStartYear.Text = startYear.Value.ToString();
                txtDescription.Text = description;
                _originalName = name;
                _originalYear = graduationYear;
                _originalStartYear = startYear;
                _originalDescription = description;
            }

            txtBatchName.Focus();
        }

        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBatchName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khóa!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBatchName.Focus();
                return;
            }

            if (!int.TryParse(txtGraduationYear.Text, out int year) || year < 2000 || year > 2100)
            {
                MessageBox.Show("Vui lòng nhập năm tốt nghiệp hợp lệ (2000-2100)!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtGraduationYear.Focus();
                return;
            }

            DialogResult = true;
            Close();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            if (IsEditMode)
            {
                txtBatchName.Text = _originalName;
                txtGraduationYear.Text = _originalYear.ToString();
                if (_originalStartYear.HasValue)
                    txtStartYear.Text = _originalStartYear.Value.ToString();
                else
                    txtStartYear.Clear();
                txtDescription.Text = _originalDescription;
            }
            else
            {
                txtBatchName.Clear();
                txtGraduationYear.Clear();
                txtStartYear.Clear();
                txtDescription.Clear();
            }
            txtBatchName.Focus();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
