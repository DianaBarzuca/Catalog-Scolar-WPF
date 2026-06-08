using System.Windows;
using Proiect.Models;
using Proiect.ViewModels;

namespace Proiect.Views
{
    public partial class DetaliiElevView : Window
    {
        // Actualizăm constructorul să ceară și username-ul
        public DetaliiElevView(Elev elev, string usernameProfesor)
        {
            InitializeComponent();
            DataContext = new ViewModels.DetaliiElevViewModel(elev, usernameProfesor);
        }
    }
}