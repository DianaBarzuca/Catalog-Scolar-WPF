using System.ComponentModel;

namespace Proiect.Models
{
    /// Conține atât datele personale, cât și asocierile cu Clasa și cu Contul de utilizator.
    public class Elev : INotifyPropertyChanged
    {
        // ===================== CÂMPURI PRIVATE =====================
        private int id;
        private int idClasa;
        private int idUtilizator;
        private string nume = string.Empty;
        private string prenume = string.Empty;
        private string numeClasa = string.Empty;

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

        public string Prenume
        {
            get => prenume;
            set { prenume = value; OnPropertyChanged(nameof(Prenume)); }
        }

        /// Numele real al clasei (ex: "12 A").
        /// Este adus automat din baza de date prin LEFT JOIN, fiind extrem de util pentru afișarea directă în tabele.
        public string NumeClasa
        {
            get => numeClasa;
            set { numeClasa = value; OnPropertyChanged(nameof(NumeClasa)); }
        }

        public int IdClasa
        {
            get => idClasa;
            set { idClasa = value; OnPropertyChanged(nameof(IdClasa)); }
        }

        /// ID-ul contului de logare asociat acestui elev din tabela 'Utilizatori'.
        public int IdUtilizator
        {
            get => idUtilizator;
            set { idUtilizator = value; OnPropertyChanged(nameof(IdUtilizator)); }
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}