using System.Windows;

namespace Proiect.Views
{
    public partial class DashboardAdminView : Window
    {
        public DashboardAdminView()
        {
            InitializeComponent();
        }

        public DashboardAdminView(string usernameAdmin)
        {
            InitializeComponent();
            DataContext = new ViewModels.DashboardAdminViewModel(usernameAdmin);
        }
    }
}