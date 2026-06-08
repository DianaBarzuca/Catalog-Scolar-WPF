using System.ComponentModel;

namespace Proiect.Models
{
    /// Implementează INotifyPropertyChanged pentru ca interfața (WPF - ex: ComboBox-urile sau Listele) 
    /// să se actualizeze instantaneu la adăugarea sau modificarea numelui.
    public class Clasa : INotifyPropertyChanged
    {
        // ===================== CÂMPURI PRIVATE =====================
        private int id;
        private string nume = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        // ===================== PROPRIETĂȚI PUBLICE =====================

        public int Id
        {
            get => id;
            set { id = value; OnPropertyChanged(nameof(Id)); }
        }

        public string Nume
        {
            get => nume;
            set { nume = value; OnPropertyChanged(nameof(Nume)); }
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}