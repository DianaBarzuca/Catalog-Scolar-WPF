using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Proiect.DataAccess;
using Proiect.Models;

namespace Proiect.ViewModels
{
    public class DashboardProfesorViewModel : INotifyPropertyChanged
    {
        // ================================= DEPENDINȚE (Repositories) =============================
        private readonly ElevRepository _elevRepository = new ElevRepository();
        private readonly ClasaRepository _clasaRepository = new ClasaRepository();
        private readonly ProfesorRepository _profesorRepository = new ProfesorRepository();

        public event PropertyChangedEventHandler? PropertyChanged;

        // ================================= PROPRIETĂȚI PROFESOR ==================================

        private string numeProfesorLogat = "Utilizator Anonim";
        /// Username-ul tehnic folosit la login (ex: "prof1"). 
        /// Este trimis mai departe ferestrelor de detalii pentru a ști cine pune notele.
        public string NumeProfesorLogat
        {
            get => numeProfesorLogat;
            set { numeProfesorLogat = value; OnPropertyChanged(nameof(NumeProfesorLogat)); }
        }

        private string numeCompletProfesor = string.Empty;
        /// Numele real al profesorului (ex: "Popescu Ion"), afișat în interfață ca mesaj de bun venit.
        public string NumeCompletProfesor
        {
            get => numeCompletProfesor;
            set { numeCompletProfesor = value; OnPropertyChanged(nameof(NumeCompletProfesor)); }
        }

        // ================================= LISTE ȘI SELECȚII (UI) ================================

        public ObservableCollection<Elev> ListaElevi { get; set; }
        public ObservableCollection<Clasa> ListaClase { get; set; }

        private Clasa? clasaSelectata;
        /// Clasa curent selectată din lista derulantă.
        /// Când valoarea se schimbă, declanșează automat reîncărcarea elevilor din acea clasă.
        public Clasa? ClasaSelectata
        {
            get => clasaSelectata;
            set
            {
                clasaSelectata = value;
                OnPropertyChanged(nameof(ClasaSelectata));

                // Magia MVVM: actualizează tabelul de elevi imediat ce ai ales altă clasă!
                if (clasaSelectata != null)
                {
                    IncarcaElevi(clasaSelectata.Id);
                }
            }
        }

        // ========================================= COMENZI =======================================

        public ICommand DeschideDetaliiCommand { get; }
        public ICommand DeschideRapoarteCommand { get; }
        public ICommand DeconectareCommand { get; }

        // ====================================== CONSTRUCTORI =====================================

        /// Constructorul apelat la rularea reală a aplicației (după logare).
        public DashboardProfesorViewModel(string usernameProfesor)
        {
            NumeProfesorLogat = usernameProfesor;
            NumeCompletProfesor = _profesorRepository.ObtineNumeCompletProfesor(usernameProfesor);

            ListaElevi = new ObservableCollection<Elev>();
            ListaClase = new ObservableCollection<Clasa>();

            DeschideDetaliiCommand = new RelayCommand(DeschideDetaliiElev);
            DeschideRapoarteCommand = new RelayCommand(DeschideRapoarte);
            DeconectareCommand = new RelayCommand(Deconectare);

            IncarcaClase();
        }

        /// Constructor gol necesar pentru Designer-ul WPF din Visual Studio.
        public DashboardProfesorViewModel()
        {
            ListaElevi = new ObservableCollection<Elev>();
            ListaClase = new ObservableCollection<Clasa>();
            DeschideRapoarteCommand = new RelayCommand(DeschideRapoarte);
            DeconectareCommand = new RelayCommand(Deconectare);
        }

        // ================================= LOGICA DE BUSINESS (Metode) ===========================

        private void IncarcaClase()
        {
            var claseDinDb = _clasaRepository.ObtineToateClasele();
            ListaClase.Clear();
            foreach (var c in claseDinDb)
            {
                ListaClase.Add(c);
            }

            // Selectăm automat prima clasă din listă, dacă există, pentru a nu avea un ecran gol
            if (ListaClase.Count > 0)
            {
                ClasaSelectata = ListaClase[0];
            }
        }

        private void IncarcaElevi(int idClasa)
        {
            var eleviDinDb = _elevRepository.ObtineEleviiDinClasa(idClasa);
            ListaElevi.Clear();
            foreach (var elev in eleviDinDb)
            {
                ListaElevi.Add(elev);
            }
        }

        private void DeschideDetaliiElev(object? parameter)
        {
            if (parameter is Elev elevSelectat)
            {
                // Trimitem mai departe elevul pe care am dat click și numele profesorului curent
                var detaliiFereastra = new Views.DetaliiElevView(elevSelectat, NumeProfesorLogat);
                detaliiFereastra.ShowDialog();
            }
        }

        private void DeschideRapoarte(object? parameter)
        {
            if (ClasaSelectata != null)
            {
                // Trimitem numele profesorului și clasa selectată către fereastra de rapoarte
                var rapoarteView = new Views.RapoarteView(NumeProfesorLogat, ClasaSelectata);
                rapoarteView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Te rog selectează o clasă mai întâi!", "Atenție", MessageBoxButton.OK, MessageBoxImage.Information);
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
}