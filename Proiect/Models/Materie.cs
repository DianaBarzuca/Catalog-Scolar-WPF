using System.ComponentModel;

namespace Proiect.Models
{
    /// Implementează INotifyPropertyChanged pentru actualizarea dinamică a interfeței (WPF).
    public class Materie : INotifyPropertyChanged
    {
        // ===================== CÂMPURI PRIVATE =====================
        private int id;
        private string denumire = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        // ===================== PROPRIETĂȚI PUBLICE =====================

        public int Id
        {
            get => id;
            set { id = value; OnPropertyChanged(nameof(Id)); }
        }

        public string Denumire
        {
            get => denumire;
            set { denumire = value; OnPropertyChanged(nameof(Denumire)); }
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}