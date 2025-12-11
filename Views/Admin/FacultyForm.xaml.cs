using System.Windows;
using System.Windows.Input;
using DoAn_QLCSV.Models;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class FacultyForm : Window
    {
        public string FacultyName => txtFacultyName.Text.Trim();
        public string ShortName => txtShortName.Text.Trim();
        public string Description => txtDescription.Text.Trim();
        public bool IsEditMode { get; private set; }
        private string _originalName;
        private string _originalShortName;
        private string _originalDescription;

        public FacultyForm(string name = "", string shortName = "", string description = "")
        {
            InitializeComponent();

            IsEditMode = !string.IsNullOrEmpty(name);
            txtTitle.Text = IsEditMode ? "📝 Sửa Thông Tin Khoa" : "➕ Thêm Khoa Mới";
            btnSave.Content = IsEditMode ? "💾 Cập nhật" : "💾 Lưu";

            if (IsEditMode)
            {
                txtFacultyName.Text = name;
                txtShortName.Text = shortName;
                txtDescription.Text = description;
                _originalName = name;
                _originalShortName = shortName;
                _originalDescription = description;
            }

            txtFacultyName.Focus();
        }

        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFacultyName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khoa!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFacultyName.Focus();
                return;
            }

            DialogResult = true;
            Close();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            if (IsEditMode)
            {
                txtFacultyName.Text = _originalName;
                txtShortName.Text = _originalShortName;
                txtDescription.Text = _originalDescription;
            }
            else
            {
                txtFacultyName.Clear();
                txtShortName.Clear();
                txtDescription.Clear();
            }
            txtFacultyName.Focus();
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
