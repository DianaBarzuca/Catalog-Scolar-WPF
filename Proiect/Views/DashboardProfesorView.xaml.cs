using System.Windows;

namespace Proiect.Views
{
    public partial class DashboardProfesorView : Window
    {
        // 1. Constructorul gol (îl punem doar ca să nu mai crape XAML-ul)
        public DashboardProfesorView()
        {
            InitializeComponent();
        }

        // 2. Constructorul nostru real pe care îl apelăm din Login
        public DashboardProfesorView(string usernameLogat)
        {
            InitializeComponent();
            DataContext = new ViewModels.DashboardProfesorViewModel(usernameLogat);
        }
    }
}