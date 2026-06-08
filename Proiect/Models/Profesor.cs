using System.ComponentModel;

namespace Proiect.Models
{
    /// Implementează INotifyPropertyChanged pentru ca tabelele din interfața Adminului să se actualizeze automat.
    public class Profesor : INotifyPropertyChanged
    {
        // ===================== CÂMPURI PRIVATE =====================
        private int id;
        private int idUtilizator;
        private string nume = string.Empty;
        private string prenume = string.Empty;
        private string usernameAsociat = string.Empty;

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

        /// Cheia străină (ID-ul) către contul tehnic de logare din tabela 'Utilizatori'.
        public int IdUtilizator
        {
            get => idUtilizator;
            set { idUtilizator = value; OnPropertyChanged(nameof(IdUtilizator)); }
        }

        /// Numele de cont (ex: "prof1") adus din baza de date prin INNER JOIN.
        /// Este folosit strict vizual, pentru a-i fi ușor adminului să vadă ce cont a asociat profesorului.
        public string UsernameAsociat
        {
            get => usernameAsociat;
            set { usernameAsociat = value; OnPropertyChanged(nameof(UsernameAsociat)); }
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}