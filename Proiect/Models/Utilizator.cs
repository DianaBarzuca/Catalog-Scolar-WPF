using System.ComponentModel;

namespace Proiect.Models
{
    /// Controlează nivelul de acces prin proprietatea 'Rol' (Administrator, Profesor sau Elev).
    public class Utilizator : INotifyPropertyChanged
    {
        // ===================== CÂMPURI PRIVATE =====================
        private int id;
        private string username = string.Empty;
        private string parola = string.Empty;
        private string rol = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        // ===================== PROPRIETĂȚI PUBLICE =====================

        public int Id
        {
            get => id;
            set { id = value; OnPropertyChanged(nameof(Id)); }
        }

        /// Numele unic de utilizator folosit la logare (ex: "admin", "prof1", "elev1").
        public string Username
        {
            get => username;
            set { username = value; OnPropertyChanged(nameof(Username)); }
        }

        /// Parola contului. Pentru acest proiect educațional, este stocată și citită în format text (plain text).
        public string Parola
        {
            get => parola;
            set { parola = value; OnPropertyChanged(nameof(Parola)); }
        }

        /// Determină ce permisiuni are contul în aplicație. 
        /// Valorile standard sunt: "Administrator", "Profesor" sau "Elev".
        public string Rol
        {
            get => rol;
            set { rol = value; OnPropertyChanged(nameof(Rol)); }
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}