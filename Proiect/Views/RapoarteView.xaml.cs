using System.Windows;
using Proiect.Models;

namespace Proiect.Views
{
    public partial class RapoarteView : Window
    {
        // Modificăm constructorul să accepte numele profesorului și clasa selectată
        public RapoarteView(string usernameProfesor, Clasa clasaSelectata)
        {
            InitializeComponent();
            DataContext = new ViewModels.RapoarteViewModel(usernameProfesor, clasaSelectata);
        }
    }
}