using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using LiveCharts;
using LiveCharts.Wpf;
using Proiect.DataAccess;
using Proiect.Models;

namespace Proiect.ViewModels
{
    public class RapoarteViewModel : INotifyPropertyChanged
    {
        // ===================== DEPENDINȚE (Repositories) =====================
        private readonly ClasaRepository _clasaRepository = new ClasaRepository();
        private readonly ElevRepository _elevRepository = new ElevRepository();
        private readonly CatalogRepository _catalogRepository = new CatalogRepository();

        public event PropertyChangedEventHandler? PropertyChanged;

        // ===================== CÂMPURI PRIVATE =====================
        private readonly string _usernameProfesor;
        private readonly List<string> _materiiPermise;

        // ===================== COLECȚII (UI) =====================
        public ObservableCollection<Clasa> ListaClase { get; set; }
        public ObservableCollection<string> ListaMaterii { get; set; }

        // ===================== PROPRIETĂȚI BINDING =====================

        private Clasa? clasaSelectata;
        public Clasa? ClasaSelectata
        {
            get => clasaSelectata;
            set
            {
                clasaSelectata = value;
                OnPropertyChanged(nameof(ClasaSelectata));
                ConstruiesteGrafic(); // Se redesenează automat la schimbarea clasei
            }
        }

        private string materieSelectata = string.Empty;
        public string MaterieSelectata
        {
            get => materieSelectata;
            set
            {
                materieSelectata = value;
                OnPropertyChanged(nameof(MaterieSelectata));
                ConstruiesteGrafic(); // Se redesenează automat la schimbarea materiei
            }
        }

        private SeriesCollection graficEvolutie = new SeriesCollection();
        public SeriesCollection GraficEvolutie
        {
            get => graficEvolutie;
            set { graficEvolutie = value; OnPropertyChanged(nameof(GraficEvolutie)); }
        }

        private List<string> eticheteNote = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" };
        /// Axa X a graficului: va afișa mereu valorile notelor posibile (de la 1 la 10).
        public List<string> EticheteNote
        {
            get => eticheteNote;
            set { eticheteNote = value; OnPropertyChanged(nameof(EticheteNote)); }
        }

        // ===================== CONSTRUCTOR =====================

        public RapoarteViewModel(string usernameProfesor, Clasa clasaInitiala)
        {
            _usernameProfesor = usernameProfesor;
            ListaClase = new ObservableCollection<Clasa>();
            ListaMaterii = new ObservableCollection<string>();

            // Restricționăm direct de la încărcare materiile disponibile
            _materiiPermise = _catalogRepository.ObtineMateriiProfesor(_usernameProfesor);

            IncarcaClase();
            IncarcaMaterii();

            // Setăm valorile implicite pentru a afișa graficul automat la deschiderea ferestrei
            if (ListaMaterii.Count > 0) MaterieSelectata = ListaMaterii[0];
            ClasaSelectata = ListaClase.FirstOrDefault(c => c.Id == clasaInitiala.Id);
        }

        // ===================== LOGICĂ DE BUSINESS =====================

        private void IncarcaClase()
        {
            var clase = _clasaRepository.ObtineToateClasele().OrderBy(c => c.Nume);
            foreach (var c in clase) ListaClase.Add(c);
        }

        private void IncarcaMaterii()
        {
            foreach (var m in _materiiPermise) ListaMaterii.Add(m);
        }

        /// Construiește un grafic de tip histogramă (ColumnSeries) pentru a arăta frecvența notelor.
        /// Calculează câți elevi din clasa respectivă au luat o anumită notă la o anumită materie.
        private void ConstruiesteGrafic()
        {
            GraficEvolutie.Clear();

            if (ClasaSelectata == null || string.IsNullOrEmpty(MaterieSelectata)) return;

            var eleviDinClasa = _elevRepository.ObtineEleviiDinClasa(ClasaSelectata.Id).ToList();

            // Creăm 10 "găleți" (index 0 pt nota 1, index 1 pt nota 2... index 9 pt nota 10)
            var frecventaNote = new int[10];

            foreach (var elev in eleviDinClasa)
            {
                var note = _catalogRepository.ObtineNoteElev(elev.Id)
                                             .Where(n => n.NumeMaterie == MaterieSelectata);

                foreach (var nota in note)
                {
                    // Dacă nota este validă (între 1 și 10), incrementăm "găleata" corespunzătoare
                    if (nota.Valoare >= 1 && nota.Valoare <= 10)
                    {
                        frecventaNote[nota.Valoare - 1]++;
                    }
                }
            }

            // Trimitem cele 10 valori (numărătoarea) către LiveCharts (Axa Y)
            var valoriGrafic = new ChartValues<int>(frecventaNote);

            GraficEvolutie.Add(new ColumnSeries
            {
                Title = $"Frecvență note ({MaterieSelectata})",
                Values = valoriGrafic,
                DataLabels = true,
                MaxColumnWidth = 50
            });
        }

        // ===================== NOTIFICARE INTERFAȚĂ (WPF) =====================

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}