using System.Windows.Controls;

namespace DoAn_QLCSV.Views.Admin
{
    public partial class ThongKe : UserControl
    {
        public ThongKe()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private async void LoadStatistics()
        {
            txtTotalSV.Text = "1250";
            txtUpcomingEvents.Text = "5";
            txtEmploymentRate.Text = "92%";
        }
    }
}