using System;
using System.ComponentModel;

namespace Proiect.Models
{
    /// Implementează INotifyPropertyChanged pentru ca interfața (WPF) să se actualizeze automat 
    /// atunci când o absență este motivată de către profesor.
    public class Absenta : INotifyPropertyChanged
    {
        // ===================== CÂMPURI PRIVATE =====================
        private int id;
        private int idElev;
        private int idMaterie;
        private string numeMaterie = string.Empty;
        private DateTime dataAbsenta = DateTime.Now;
        private bool motivata;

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

        /// Numele real al materiei (adus din baza de date prin JOIN), folosit pentru afișare.
        public string NumeMaterie
        {
            get => numeMaterie;
            set { numeMaterie = value; OnPropertyChanged(nameof(NumeMaterie)); }
        }

        public DateTime DataAbsenta
        {
            get => dataAbsenta;
            set { dataAbsenta = value; OnPropertyChanged(nameof(DataAbsenta)); }
        }

        /// Indică statusul absenței: Nemotivată (False) sau Motivată (True).
        public bool Motivata
        {
            get => motivata;
            set { motivata = value; OnPropertyChanged(nameof(Motivata)); }
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            // Apeleaza evenimentul doar dacă nu este null
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}