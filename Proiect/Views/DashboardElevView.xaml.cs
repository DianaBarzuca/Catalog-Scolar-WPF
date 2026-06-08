using System.Windows;

namespace Proiect.Views
{
    public partial class DashboardElevView : Window
    {
        public DashboardElevView()
        {
            InitializeComponent();
        }

        public DashboardElevView(int idUtilizator)
        {
            InitializeComponent();
            DataContext = new ViewModels.DashboardElevViewModel(idUtilizator);
        }
    }
}