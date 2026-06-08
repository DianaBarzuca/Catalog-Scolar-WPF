using System;
using System.Collections.Generic;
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
    public class DashboardElevViewModel : INotifyPropertyChanged
    {
        // ================================= DEPENDINȚE (Repositories) =============================
        private readonly CatalogRepository _catalogRepository = new CatalogRepository();
        private readonly ElevRepository _elevRepository = new ElevRepository();

        public event PropertyChangedEventHandler? PropertyChanged;

        // ================================= COLECȚII DE DATE (WPF) ================================
        public ObservableCollection<Nota> ListaNote { get; set; }
        public ObservableCollection<Absenta> ListaAbsente { get; set; }
        public ObservableCollection<MedieMaterie> ListaMedii { get; set; }
        public ObservableCollection<NotificareItem> ListaNotificari { get; set; }
        public ObservableCollection<string> ListaMaterii { get; set; }


        // ============================== PROPRIETĂȚI PENTRU INTERFAȚĂ =============================

        // --- Profil Elev ---
        public Elev? ElevLogat { get; set; }
        public string MesajBunVenit => ElevLogat != null ? $"Bun venit, {ElevLogat.Prenume} {ElevLogat.Nume}!" : "Elev negăsit!";
        public string ClasaElevului => ElevLogat != null ? $"Clasa: {ElevLogat.NumeClasa}" : "";

        // --- Statistici ---
        private string mediaGenerala = "-";
        public string MediaGenerala { get => mediaGenerala; set { mediaGenerala = value; OnPropertyChanged(nameof(MediaGenerala)); } }

        private int absenteNemotivate = 0;
        public int AbsenteNemotivate { get => absenteNemotivate; set { absenteNemotivate = value; OnPropertyChanged(nameof(AbsenteNemotivate)); } }

        // --- Navigare Tab-uri ---
        private int indexPagina = 0;
        public int IndexPagina { get => indexPagina; set { indexPagina = value; OnPropertyChanged(nameof(IndexPagina)); } }

        // --- Grafic Evoluție ---
        private string materieSelectata = "Toate";
        public string MaterieSelectata
        {
            get => materieSelectata;
            set
            {
                materieSelectata = value;
                OnPropertyChanged(nameof(MaterieSelectata));
                ConstruiesteGrafic(); // Redesenare automată a graficului când elevul alege altă materie
            }
        }

        private SeriesCollection graficEvolutie = new SeriesCollection();
        public SeriesCollection GraficEvolutie { get => graficEvolutie; set { graficEvolutie = value; OnPropertyChanged(nameof(GraficEvolutie)); } }


        // ========================================= COMENZI =======================================
        public ICommand SchimbaPaginaCommand { get; }
        public ICommand DeconectareCommand { get; }


        // ====================================== CONSTRUCTORI =====================================

        /// Constructorul apelat la logarea cu succes a unui elev.
        public DashboardElevViewModel(int idUtilizator)
        {
            ListaNote = new ObservableCollection<Nota>();
            ListaAbsente = new ObservableCollection<Absenta>();
            ListaMedii = new ObservableCollection<MedieMaterie>();
            ListaMaterii = new ObservableCollection<string>();
            ListaNotificari = new ObservableCollection<NotificareItem>();

            SchimbaPaginaCommand = new RelayCommand(SchimbaPagina);
            DeconectareCommand = new RelayCommand(Deconectare);

            // Găsim cine s-a logat și îi aducem toate datele din catalog
            ElevLogat = _elevRepository.ObtineElevDupaIdUtilizator(idUtilizator);
            if (ElevLogat != null)
            {
                IncarcaDateCatalog();
            }
        }

        /// Constructor gol necesar pentru Designer-ul WPF din Visual Studio.
        public DashboardElevViewModel()
        {
            ListaNote = new ObservableCollection<Nota>();
            ListaAbsente = new ObservableCollection<Absenta>();
            ListaMedii = new ObservableCollection<MedieMaterie>();
            ListaMaterii = new ObservableCollection<string>();
            ListaNotificari = new ObservableCollection<NotificareItem>();

            SchimbaPaginaCommand = new RelayCommand(SchimbaPagina);
            DeconectareCommand = new RelayCommand(Deconectare);
        }


        // ================================= LOGICA DE BUSINESS (Metode) ===========================

        private void IncarcaDateCatalog()
        {
            ListaNote.Clear();
            foreach (var nota in _catalogRepository.ObtineNoteElev(ElevLogat!.Id)) ListaNote.Add(nota);

            ListaAbsente.Clear();
            foreach (var abs in _catalogRepository.ObtineAbsenteElev(ElevLogat.Id)) ListaAbsente.Add(abs);

            // Calculăm rapid numărul de absențe care trebuie rezolvate
            AbsenteNemotivate = ListaAbsente.Count(a => !a.Motivata);

            CalculeazaMedii();
            IncarcaMaterii();
            GenereazaNotificari();
        }

        /// Calculează media pentru fiecare materie în parte și apoi media generală a elevului.
        private void CalculeazaMedii()
        {
            ListaMedii.Clear();
            var grupuriNote = ListaNote.GroupBy(n => n.NumeMaterie);

            foreach (var grup in grupuriNote)
            {
                double media = Math.Round(grup.Average(n => n.Valoare), 2);
                ListaMedii.Add(new MedieMaterie { Materie = grup.Key, ValoareMedie = media });
            }

            if (ListaMedii.Count > 0)
            {
                MediaGenerala = Math.Round(ListaMedii.Average(m => m.ValoareMedie), 2).ToString("0.00");
            }
        }

        private void IncarcaMaterii()
        {
            ListaMaterii.Clear();
            ListaMaterii.Add("Toate");
            materieSelectata = "Toate";
            OnPropertyChanged(nameof(MaterieSelectata));

            var materiiUnice = ListaNote.Select(n => n.NumeMaterie).Distinct().OrderBy(m => m);
            foreach (var m in materiiUnice) ListaMaterii.Add(m);

            ConstruiesteGrafic();
        }

        /// Procesează notele elevului pentru a fi afișate în chart-ul vizual (LiveCharts).
        private void ConstruiesteGrafic()
        {
            GraficEvolutie.Clear();
            var noteDeAfisat = ListaNote.AsEnumerable();

            // Dacă elevul alege o singură materie din meniu, filtrăm datele
            if (!string.IsNullOrEmpty(MaterieSelectata) && MaterieSelectata != "Toate")
            {
                noteDeAfisat = noteDeAfisat.Where(n => n.NumeMaterie == MaterieSelectata);
            }

            var grupuriNote = noteDeAfisat.GroupBy(n => n.NumeMaterie);

            foreach (var grup in grupuriNote)
            {
                var valoriNote = new ChartValues<double>();

                // Le așezăm în ordinea în care au fost luate
                foreach (var nota in grup.OrderBy(n => n.DataNota)) valoriNote.Add(nota.Valoare);

                GraficEvolutie.Add(new LineSeries
                {
                    Title = grup.Key,
                    Values = valoriNote,
                    DataLabels = true,
                    LineSmoothness = 0.5
                });
            }
        }

        /// Transformă atât notele cât și absențele într-un feed comun de tip "Timeline",
        /// ordonat descrescător după dată.
        private void GenereazaNotificari()
        {
            ListaNotificari.Clear();
            var toateEvenimentele = new List<NotificareItem>();

            // 1. Convertim notele în notificări
            foreach (var nota in ListaNote)
            {
                toateEvenimentele.Add(new NotificareItem
                {
                    Mesaj = $"Ai primit nota {nota.Valoare} la {nota.NumeMaterie}.",
                    DataText = nota.DataNota.ToString("dd.MM.yyyy"),
                    DataOrdonare = nota.DataNota,
                    Culoare = "#2ECC71", // Verde
                    Iconita = "📝"
                });
            }

            // 2. Convertim absențele în notificări
            foreach (var abs in ListaAbsente)
            {
                string status = abs.Motivata ? " (Motivată)" : "";
                string culoare = abs.Motivata ? "#F39C12" : "#E74C3C"; // Portocaliu pt motivată, Roșu pt nemotivată
                toateEvenimentele.Add(new NotificareItem
                {
                    Mesaj = $"Absență nouă la {abs.NumeMaterie}{status}.",
                    DataText = abs.DataAbsenta.ToString("dd.MM.yyyy"),
                    DataOrdonare = abs.DataAbsenta,
                    Culoare = culoare,
                    Iconita = abs.Motivata ? "✅" : "⚠️"
                });
            }

            // 3. Afișăm doar cele mai recente 10 evenimente
            var celeMaiRecente = toateEvenimentele.OrderByDescending(n => n.DataOrdonare).Take(10);
            foreach (var notificare in celeMaiRecente) ListaNotificari.Add(notificare);
        }

        // ===================================== RUTINE UI =========================================

        private void SchimbaPagina(object? parameter)
        {
            if (parameter is string indexStr && int.TryParse(indexStr, out int index))
            {
                IndexPagina = index;
            }
        }

        private void Deconectare(object? parameter)
        {
            if (parameter is Window fereastraCurenta)
            {
                var loginView = new Views.LoginView();
                loginView.Show();
                fereastraCurenta.Close();
            }
        }

        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // =============================== CLASE AUXILIARE (Modele UI) =============================

    /// Structură folosită exclusiv pentru interfață, pentru a formata notificările (Timeline-ul elevului).
    public class NotificareItem
    {
        public string Mesaj { get; set; } = string.Empty;
        public string DataText { get; set; } = string.Empty;
        public DateTime DataOrdonare { get; set; }
        public string Culoare { get; set; } = "#34495E";
        public string Iconita { get; set; } = "🔔";
    }
}