using System.Windows;
using System.Windows.Input;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class MajorForm : Window
    {
        public string MajorName => txtMajorName.Text.Trim();
        public string Code => txtMajorCode.Text.Trim();
        public bool IsEditMode { get; private set; }
        private string _originalName;
        private string _originalCode;

        public MajorForm(string facultyName, bool isEditMode = false, string name = "", string code = "")
        {
            InitializeComponent();

            txtFacultyInfo.Text = $"🏫 {facultyName}";
            IsEditMode = isEditMode;
            txtTitle.Text = IsEditMode ? "📝 Sửa Thông Tin Ngành" : "➕ Thêm Ngành Mới";
            btnSave.Content = IsEditMode ? "💾 Cập nhật" : "💾 Lưu";

            if (IsEditMode)
            {
                txtMajorName.Text = name;
                txtMajorCode.Text = code;
                _originalName = name;
                _originalCode = code;
            }

            txtMajorName.Focus();
        }

        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMajorName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên ngành!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMajorName.Focus();
                return;
            }

            DialogResult = true;
            Close();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            if (IsEditMode)
            {
                txtMajorName.Text = _originalName;
                txtMajorCode.Text = _originalCode;
            }
            else
            {
                txtMajorName.Clear();
                txtMajorCode.Clear();
            }
            txtMajorName.Focus();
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
