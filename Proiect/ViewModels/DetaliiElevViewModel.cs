using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using LiveCharts;
using LiveCharts.Wpf;
using Proiect.DataAccess;
using Proiect.Models;

namespace Proiect.ViewModels
{
    // ===================== CLASE AUXILIARE =====================

    /// Model simplu pentru a afișa mediile calculate în interfață.
    public class MedieMaterie
    {
        public string Materie { get; set; } = string.Empty;
        public double ValoareMedie { get; set; }
    }

    // ===================== VIEW MODEL PRINCIPAL =====================

    public class DetaliiElevViewModel : INotifyPropertyChanged
    {
        // ===================== DEPENDINȚE =====================
        private readonly CatalogRepository _catalogRepository = new CatalogRepository();
        public event PropertyChangedEventHandler? PropertyChanged;

        // ===================== DATE GENERALE =====================

        public Elev ElevSelectat { get; set; }
        public string UsernameProfesor { get; set; }

        /// Titlul dinamic al ferestrei, generat pe baza elevului selectat.
        public string TitluFereastra => $"Situație școlară: {ElevSelectat.Nume} {ElevSelectat.Prenume} (Clasa: {ElevSelectat.NumeClasa})";

        // ===================== COLECȚII (UI) =====================

        public ObservableCollection<Nota> ListaNote { get; set; }
        public ObservableCollection<Absenta> ListaAbsente { get; set; }
        public ObservableCollection<MedieMaterie> ListaMedii { get; set; }

        /// Lista materiilor la care profesorul logat are dreptul să predea/noteze.
        public ObservableCollection<string> ListaMaterii { get; set; }

        // ===================== PROPRIETĂȚI BINDING =====================

        private string materieSelectata = string.Empty;
        public string MaterieSelectata
        {
            get => materieSelectata;
            set { materieSelectata = value; OnPropertyChanged(nameof(MaterieSelectata)); }
        }

        private SeriesCollection graficEvolutie = new SeriesCollection();
        public SeriesCollection GraficEvolutie
        {
            get => graficEvolutie;
            set { graficEvolutie = value; OnPropertyChanged(nameof(GraficEvolutie)); }
        }

        private string valoareNotaNoua = string.Empty;
        public string ValoareNotaNoua
        {
            get => valoareNotaNoua;
            set { valoareNotaNoua = value; OnPropertyChanged(nameof(ValoareNotaNoua)); }
        }

        private DateTime dataAbsentaSelectata = DateTime.Now;
        public DateTime DataAbsentaSelectata
        {
            get => dataAbsentaSelectata;
            set { dataAbsentaSelectata = value; OnPropertyChanged(nameof(DataAbsentaSelectata)); }
        }

        // ===================== COMENZI =====================

        public ICommand AdaugaNotaCommand { get; }
        public ICommand AdaugaAbsentaCommand { get; }
        public ICommand MotiveazaAbsentaCommand { get; }
        public ICommand StergeNotaCommand { get; }
        public ICommand StergeAbsentaCommand { get; }

        // ===================== CONSTRUCTOR =====================

        public DetaliiElevViewModel(Elev elev, string usernameProfesor)
        {
            ElevSelectat = elev;
            UsernameProfesor = usernameProfesor;

            ListaNote = new ObservableCollection<Nota>();
            ListaAbsente = new ObservableCollection<Absenta>();
            ListaMedii = new ObservableCollection<MedieMaterie>();
            ListaMaterii = new ObservableCollection<string>();

            // Restricționăm direct de la încărcare materiile disponibile în ComboBox
            IncarcaMateriiProfesor();

            AdaugaNotaCommand = new RelayCommand(AdaugaNota);
            AdaugaAbsentaCommand = new RelayCommand(AdaugaAbsenta);
            MotiveazaAbsentaCommand = new RelayCommand(MotiveazaAbsenta);
            StergeNotaCommand = new RelayCommand(StergeNota);
            StergeAbsentaCommand = new RelayCommand(StergeAbsenta);

            IncarcaDateCatalog();
        }

        // ===================== LOGICĂ DE BUSINESS =====================

        /// Extrage doar materiile pe care profesorul conectat are permisiunea să le gestioneze.
        private void IncarcaMateriiProfesor()
        {
            ListaMaterii.Clear();
            var materiiPermise = _catalogRepository.ObtineMateriiProfesor(UsernameProfesor);

            foreach (var materie in materiiPermise) ListaMaterii.Add(materie);

            if (ListaMaterii.Count > 0) MaterieSelectata = ListaMaterii[0];
        }

        /// Funcție utilitară pentru a face traducerea între numele materiei selectate din UI 
        /// și ID-ul real necesar pentru scrierea în baza de date SQL.
        private int ObtineIdMaterieDupaNume(string numeMaterie)
        {
            switch (numeMaterie)
            {
                case "Romana": return 1;
                case "Matematica": return 2;
                case "Informatica": return 3;
                case "Istorie": return 4;
                case "Geografie": return 5;
                case "Chimie": return 6;
                case "Biologie": return 7;
                case "Sport": return 8;
                case "Muzica": return 9;
                case "Desen": return 10;
                default: return 1;
            }
        }

        private void AdaugaNota(object? parameter)
        {
            if (string.IsNullOrEmpty(MaterieSelectata))
            {
                MessageBox.Show("Acest profesor nu are nicio materie asociată!", "Atenție", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (int.TryParse(ValoareNotaNoua, out int notaReala) && notaReala >= 1 && notaReala <= 10)
            {
                var notaNoua = new Nota
                {
                    IdElev = ElevSelectat.Id,
                    IdMaterie = ObtineIdMaterieDupaNume(MaterieSelectata),
                    Valoare = notaReala,
                    DataNota = DateTime.Now
                };

                _catalogRepository.AdaugaNota(notaNoua);
                ValoareNotaNoua = string.Empty;
                IncarcaDateCatalog();
            }
            else MessageBox.Show("Te rog introdu o notă validă între 1 și 10!", "Eroare Notă", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void AdaugaAbsenta(object? parameter)
        {
            if (string.IsNullOrEmpty(MaterieSelectata)) return;

            var absentaNoua = new Absenta
            {
                IdElev = ElevSelectat.Id,
                IdMaterie = ObtineIdMaterieDupaNume(MaterieSelectata),
                DataAbsenta = DataAbsentaSelectata
            };

            _catalogRepository.AdaugaAbsenta(absentaNoua);
            IncarcaDateCatalog();
        }

        private void MotiveazaAbsenta(object? parameter)
        {
            if (parameter is Absenta absentaSelectata && !absentaSelectata.Motivata)
            {
                _catalogRepository.MotiveazaAbsenta(absentaSelectata.Id);
                IncarcaDateCatalog();
            }
        }

        private void StergeNota(object? parameter)
        {
            if (parameter is Nota notaSelectata)
            {
                if (MessageBox.Show($"Ești sigur/ă că vrei să ștergi nota {notaSelectata.Valoare} la {notaSelectata.NumeMaterie}?", "Confirmare", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _catalogRepository.StergeNota(notaSelectata.Id);
                    IncarcaDateCatalog();
                }
            }
        }

        private void StergeAbsenta(object? parameter)
        {
            if (parameter is Absenta absentaSelectata)
            {
                if (MessageBox.Show($"Ești sigur/ă că vrei să ștergi absența la {absentaSelectata.NumeMaterie}?", "Confirmare", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _catalogRepository.StergeAbsenta(absentaSelectata.Id);
                    IncarcaDateCatalog();
                }
            }
        }

        /// Prelucrează și filtrează datele din catalog.
        /// Un profesor va vedea STRICT notele și absențele de la materiile pe care este autorizat să le predea.
        private void IncarcaDateCatalog()
        {
            ListaNote.Clear();
            var noteElev = _catalogRepository.ObtineNoteElev(ElevSelectat.Id);
            foreach (var nota in noteElev.Where(n => ListaMaterii.Contains(n.NumeMaterie))) ListaNote.Add(nota);

            ListaAbsente.Clear();
            var absenteElev = _catalogRepository.ObtineAbsenteElev(ElevSelectat.Id);
            foreach (var abs in absenteElev.Where(a => ListaMaterii.Contains(a.NumeMaterie))) ListaAbsente.Add(abs);

            CalculeazaMedii();
        }

        private void CalculeazaMedii()
        {
            ListaMedii.Clear();
            var grupuriNote = ListaNote.GroupBy(n => n.NumeMaterie);

            foreach (var grup in grupuriNote)
            {
                double media = Math.Round(grup.Average(n => n.Valoare), 2);
                ListaMedii.Add(new MedieMaterie { Materie = grup.Key, ValoareMedie = media });
            }
        }

        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}