using System;
using System.ComponentModel;

namespace Proiect.Models
{
    /// Implementează INotifyPropertyChanged pentru ca tabelele și graficele (WPF) 
    /// să se actualizeze în timp real când se adaugă sau se șterge o notă.
    public class Nota : INotifyPropertyChanged
    {
        // ===================== CÂMPURI PRIVATE =====================
        private int id;
        private int idElev;
        private int idMaterie;
        private int valoare;
        private string numeMaterie = string.Empty;
        private DateTime dataNota = DateTime.Now;

        public event PropertyChangedEventHandler? PropertyChanged;

        // ===================== PROPRIETĂȚI PUBLICE =====================

        public int Id
        {
            get => id;
            set { id = value; OnPropertyChanged(nameof(Id)); }
        }

        public int IdElev
        {
            get => idElev;
            set { idElev = value; OnPropertyChanged(nameof(IdElev)); }
        }

        public int IdMaterie
        {
            get => idMaterie;
            set { idMaterie = value; OnPropertyChanged(nameof(IdMaterie)); }
        }

        /// Nota propriu-zisă (o valoare, de obicei, de la 1 la 10).
        public int Valoare
        {
            get => valoare;
            set { valoare = value; OnPropertyChanged(nameof(Valoare)); }
        }

        /// Numele real al materiei la care s-a luat nota (adus din DB prin LEFT JOIN).
        /// Ideal pentru a afișa direct "Matematică" în catalog, nu ID-ul "2".
        public string NumeMaterie
        {
            get => numeMaterie;
            set { numeMaterie = value; OnPropertyChanged(nameof(NumeMaterie)); }
        }

        /// Data calendaristică la care a fost acordată evaluarea.
        public DateTime DataNota
        {
            get => dataNota;
            set { dataNota = value; OnPropertyChanged(nameof(DataNota)); }
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}