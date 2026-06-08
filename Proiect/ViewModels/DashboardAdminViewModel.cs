using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Proiect.DataAccess;
using Proiect.Models;

namespace Proiect.ViewModels
{
    public class DashboardAdminViewModel : INotifyPropertyChanged
    {
        // ================================= DEPENDINȚE (Repositories) =============================
        private readonly UtilizatorRepository _utilizatorRepository = new UtilizatorRepository();
        private readonly ClasaRepository _clasaRepository = new ClasaRepository();
        private readonly ElevRepository _elevRepository = new ElevRepository();
        private readonly IstoricRepository _istoricRepository = new IstoricRepository();
        private readonly ProfesorRepository _profesorRepository = new ProfesorRepository();

        public event PropertyChangedEventHandler? PropertyChanged;

        // ================================= COLECȚII DE DATE (Oglinda UI) =========================

        // --- UTILIZATORI ---
        public ObservableCollection<Utilizator> ListaUtilizatori { get; set; }
        private List<Utilizator> _totiUtilizatorii = new List<Utilizator>();

        // --- CLASE ---
        public ObservableCollection<Clasa> ListaClase { get; set; }
        public ObservableCollection<string> OptiuniFiltruClase { get; set; }

        // --- ELEVI ---
        public ObservableCollection<Elev> ListaElevi { get; set; }
        private List<Elev> _totiElevii = new List<Elev>();
        public ObservableCollection<Utilizator> ListaConturiElevi { get; set; }

        // --- PROFESORI ---
        public ObservableCollection<Profesor> ListaProfesori { get; set; }
        public ObservableCollection<Utilizator> ListaConturiProfesori { get; set; }

        // NOU: Lista de materii disponibile pentru dropdown
        public ObservableCollection<string> ListaMateriiDisponibile { get; set; }

        // --- ISTORIC ---
        public ObservableCollection<ActiuneIstoric> ListaIstoric { get; set; }


        // ============================== PROPRIETĂȚI DE BINDING (Formulare) =======================

        // --- Tab Utilizatori ---
        private string filtruRolSelectat = "Toate";
        public string FiltruRolSelectat { get => filtruRolSelectat; set { filtruRolSelectat = value; OnPropertyChanged(nameof(FiltruRolSelectat)); AplicaFiltreSiSortare(); } }

        private bool sortareAlfabetica = false;
        public bool SortareAlfabetica { get => sortareAlfabetica; set { sortareAlfabetica = value; OnPropertyChanged(nameof(SortareAlfabetica)); AplicaFiltreSiSortare(); } }

        private string usernameNou = string.Empty;
        public string UsernameNou { get => usernameNou; set { usernameNou = value; OnPropertyChanged(nameof(UsernameNou)); } }

        private string parolaNoua = string.Empty;
        public string ParolaNoua { get => parolaNoua; set { parolaNoua = value; OnPropertyChanged(nameof(ParolaNoua)); } }

        private int indexRolNou = 0;
        public int IndexRolNou { get => indexRolNou; set { indexRolNou = value; OnPropertyChanged(nameof(IndexRolNou)); } }

        // --- Tab Clase ---
        private string numeClasaNoua = string.Empty;
        public string NumeClasaNoua { get => numeClasaNoua; set { numeClasaNoua = value; OnPropertyChanged(nameof(NumeClasaNoua)); } }

        // --- Tab Elevi ---
        private string filtruClasaSelectat = "Toate";
        public string FiltruClasaSelectat { get => filtruClasaSelectat; set { filtruClasaSelectat = value; OnPropertyChanged(nameof(FiltruClasaSelectat)); AplicaFiltreSiSortareElevi(); } }

        private bool sortareAlfabeticaElevi = false;
        public bool SortareAlfabeticaElevi { get => sortareAlfabeticaElevi; set { sortareAlfabeticaElevi = value; OnPropertyChanged(nameof(SortareAlfabeticaElevi)); AplicaFiltreSiSortareElevi(); } }

        private string numeElevNou = string.Empty;
        public string NumeElevNou { get => numeElevNou; set { numeElevNou = value; OnPropertyChanged(nameof(NumeElevNou)); } }

        private string prenumeElevNou = string.Empty;
        public string PrenumeElevNou { get => prenumeElevNou; set { prenumeElevNou = value; OnPropertyChanged(nameof(PrenumeElevNou)); } }

        private Clasa? clasaSelectata;
        public Clasa? ClasaSelectata { get => clasaSelectata; set { clasaSelectata = value; OnPropertyChanged(nameof(ClasaSelectata)); } }

        private Utilizator? contSelectat;
        public Utilizator? ContSelectat { get => contSelectat; set { contSelectat = value; OnPropertyChanged(nameof(ContSelectat)); } }

        // --- Tab Profesori ---
        private string numeProfesorNou = string.Empty;
        public string NumeProfesorNou { get => numeProfesorNou; set { numeProfesorNou = value; OnPropertyChanged(nameof(NumeProfesorNou)); } }

        private string prenumeProfesorNou = string.Empty;
        public string PrenumeProfesorNou { get => prenumeProfesorNou; set { prenumeProfesorNou = value; OnPropertyChanged(nameof(PrenumeProfesorNou)); } }

        private Utilizator? contProfesorSelectat;
        public Utilizator? ContProfesorSelectat { get => contProfesorSelectat; set { contProfesorSelectat = value; OnPropertyChanged(nameof(ContProfesorSelectat)); } }

        // NOU: Materia aleasă pentru noul profesor
        private string materieProfesorNou = string.Empty;
        public string MaterieProfesorNou
        {
            get => materieProfesorNou;
            set { materieProfesorNou = value; OnPropertyChanged(nameof(MaterieProfesorNou)); }
        }

        // ========================================= COMENZI =======================================
        public ICommand AdaugaUtilizatorCommand { get; }
        public ICommand StergeUtilizatorCommand { get; }

        public ICommand AdaugaClasaCommand { get; }
        public ICommand StergeClasaCommand { get; }

        public ICommand AdaugaElevCommand { get; }
        public ICommand StergeElevCommand { get; }

        public ICommand AdaugaProfesorCommand { get; }
        public ICommand StergeProfesorCommand { get; }

        public ICommand DeconectareCommand { get; }


        // ====================================== CONSTRUCTORI =====================================

        public DashboardAdminViewModel(string username)
        {
            ListaUtilizatori = new ObservableCollection<Utilizator>();
            ListaClase = new ObservableCollection<Clasa>();
            ListaElevi = new ObservableCollection<Elev>();
            ListaConturiElevi = new ObservableCollection<Utilizator>();
            OptiuniFiltruClase = new ObservableCollection<string>();
            ListaIstoric = new ObservableCollection<ActiuneIstoric>();
            ListaProfesori = new ObservableCollection<Profesor>();
            ListaConturiProfesori = new ObservableCollection<Utilizator>();

            // NOU: Populăm materiile disponibile
            ListaMateriiDisponibile = new ObservableCollection<string>
            {
                "Romana", "Matematica", "Informatica", "Istorie", "Geografie",
                "Chimie", "Biologie", "Sport", "Muzica", "Desen"
            };

            AdaugaUtilizatorCommand = new RelayCommand(AdaugaUtilizator);
            StergeUtilizatorCommand = new RelayCommand(StergeUtilizator);
            AdaugaClasaCommand = new RelayCommand(AdaugaClasa);
            StergeClasaCommand = new RelayCommand(StergeClasa);
            AdaugaElevCommand = new RelayCommand(AdaugaElev);
            StergeElevCommand = new RelayCommand(StergeElev);
            AdaugaProfesorCommand = new RelayCommand(AdaugaProfesor);
            StergeProfesorCommand = new RelayCommand(StergeProfesor);
            DeconectareCommand = new RelayCommand(Deconectare);

            IncarcaToateDatele();
        }

        public DashboardAdminViewModel()
        {
            ListaIstoric = new ObservableCollection<ActiuneIstoric>();
            DeconectareCommand = new RelayCommand(Deconectare);
        }


        // ================================= LOGICA DE BUSINESS (Metode) ===========================

        private void IncarcaToateDatele()
        {
            IncarcaUtilizatori();
            IncarcaClase();
            IncarcaElevi();
            IncarcaProfesori();
            IncarcaIstoric();
        }

        // --------------------------- MODUL ISTORIC ---------------------------
        private void IncarcaIstoric()
        {
            ListaIstoric.Clear();
            foreach (var log in _istoricRepository.ObtineIstoric()) ListaIstoric.Add(log);
        }

        // --------------------------- MODUL UTILIZATORI ---------------------------
        private void IncarcaUtilizatori()
        {
            _totiUtilizatorii = _utilizatorRepository.ObtineTotiUtilizatorii();
            AplicaFiltreSiSortare();
            ActualizeazaConturiPentruComboBox();
        }

        private void AplicaFiltreSiSortare()
        {
            var rezultate = _totiUtilizatorii.AsEnumerable();
            if (FiltruRolSelectat != "Toate") rezultate = rezultate.Where(u => u.Rol == FiltruRolSelectat);
            if (SortareAlfabetica) rezultate = rezultate.OrderBy(u => u.Username);
            else rezultate = rezultate.OrderBy(u => u.Id);

            ListaUtilizatori.Clear();
            foreach (var u in rezultate) ListaUtilizatori.Add(u);
        }

        private void ActualizeazaConturiPentruComboBox()
        {
            ListaConturiElevi.Clear();
            ListaConturiProfesori.Clear();

            var doarElevi = _totiUtilizatorii.Where(u => u.Rol == "Elev").OrderBy(u => u.Username);
            foreach (var cont in doarElevi) ListaConturiElevi.Add(cont);

            var doarProfesori = _totiUtilizatorii.Where(u => u.Rol == "Profesor").OrderBy(u => u.Username);
            foreach (var cont in doarProfesori) ListaConturiProfesori.Add(cont);
        }

        private void AdaugaUtilizator(object? parameter)
        {
            if (!string.IsNullOrWhiteSpace(UsernameNou) && !string.IsNullOrWhiteSpace(ParolaNoua))
            {
                string rolSelectat = IndexRolNou == 0 ? "Elev" : (IndexRolNou == 1 ? "Profesor" : "Administrator");
                _utilizatorRepository.AdaugaUtilizator(new Utilizator { Username = UsernameNou, Parola = ParolaNoua, Rol = rolSelectat });

                _istoricRepository.AdaugaActiune("Administrator", $"A creat contul nou de {rolSelectat}: '{UsernameNou}'");

                UsernameNou = string.Empty; ParolaNoua = string.Empty; IndexRolNou = 0;
                IncarcaUtilizatori();
                IncarcaIstoric();
            }
            else MessageBox.Show("Completează username-ul și parola!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void StergeUtilizator(object? parameter)
        {
            if (parameter is Utilizator user && user.Username != "admin")
            {
                if (MessageBox.Show($"Sigur ștergi contul {user.Username}?", "Confirmare", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _utilizatorRepository.StergeUtilizator(user.Id);
                    _istoricRepository.AdaugaActiune("Administrator", $"A șters contul '{user.Username}'");

                    IncarcaUtilizatori();
                    IncarcaIstoric();
                }
            }
            else if (parameter is Utilizator u && u.Username == "admin")
                MessageBox.Show("Nu poți șterge contul principal!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // --------------------------- MODUL PROFESORI ---------------------------
        private void IncarcaProfesori()
        {
            ListaProfesori.Clear();
            foreach (var p in _profesorRepository.ObtineTotiProfesorii()) ListaProfesori.Add(p);
        }

        // În metoda AdaugaProfesor, facem loop prin selecții
        private void AdaugaProfesor(object? parameter)
        {
            // Primim controlul ListBox direct din view prin CommandParameter
            if (parameter is System.Windows.Controls.ListBox listaMateriiSelectate &&
                !string.IsNullOrWhiteSpace(NumeProfesorNou) && !string.IsNullOrWhiteSpace(PrenumeProfesorNou) && ContProfesorSelectat != null)
            {
                // Ne asigurăm că a selectat măcar o materie înainte să salvăm
                if (listaMateriiSelectate.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Selectează cel puțin o materie predată!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _profesorRepository.AdaugaProfesor(new Profesor { Nume = NumeProfesorNou, Prenume = PrenumeProfesorNou, IdUtilizator = ContProfesorSelectat.Id });

                // Creăm o listă temporară în care să punem materiile (ne ajută la mesajul din Istoric)
                var materiiSalvate = new List<string>();

                // Iterăm DOAR prin ce a selectat utilizatorul direct în controlul grafic (ListBox)
                foreach (var item in listaMateriiSelectate.SelectedItems)
                {
                    string numeMaterie = item.ToString();
                    _profesorRepository.AsociazaMaterieProfesor(ContProfesorSelectat.Username, numeMaterie);
                    materiiSalvate.Add(numeMaterie);
                }

                // Folosim lista temporară pentru a genera textul pentru Audit Log
                _istoricRepository.AdaugaActiune("Administrator", $"A asociat profesorul '{NumeProfesorNou} {PrenumeProfesorNou}' materiilor: {string.Join(", ", materiiSalvate)}");

                // Curățăm formularul
                NumeProfesorNou = string.Empty;
                PrenumeProfesorNou = string.Empty;
                ContProfesorSelectat = null;
                listaMateriiSelectate.UnselectAll(); // Scoatem selecțiile din interfață pentru următorul profesor

                IncarcaProfesori();
                IncarcaIstoric();
            }
            else
            {
                MessageBox.Show("Completează numele, prenumele și selectează un cont!", "Date Incomplete", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void StergeProfesor(object? parameter)
        {
            if (parameter is Profesor prof)
            {
                if (MessageBox.Show($"Sigur ștergi asocierea pentru {prof.Nume} {prof.Prenume}?", "Confirmare", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _profesorRepository.StergeProfesor(prof.Id);
                    _istoricRepository.AdaugaActiune("Administrator", $"A șters profesorul '{prof.Nume} {prof.Prenume}'");

                    IncarcaProfesori();
                    IncarcaIstoric();
                }
            }
        }

        // --------------------------- MODUL CLASE ---------------------------
        private void IncarcaClase()
        {
            ListaClase.Clear();
            var clase = _clasaRepository.ObtineToateClasele().OrderBy(c => ExtrageNumarClasa(c.Nume)).ThenBy(c => c.Nume).ToList();

            OptiuniFiltruClase.Clear(); OptiuniFiltruClase.Add("Toate");
            foreach (var clasa in clase) { ListaClase.Add(clasa); OptiuniFiltruClase.Add(clasa.Nume); }
            IncarcaElevi();
        }

        private int ExtrageNumarClasa(string numeClasa)
        {
            var match = Regex.Match(numeClasa, @"^\d+");
            if (match.Success && int.TryParse(match.Value, out int numar)) return numar;
            return 99;
        }

        private void AdaugaClasa(object? parameter)
        {
            if (!string.IsNullOrWhiteSpace(NumeClasaNoua))
            {
                _clasaRepository.AdaugaClasa(new Clasa { Nume = NumeClasaNoua.Trim() });
                _istoricRepository.AdaugaActiune("Administrator", $"A creat o clasă nouă: '{NumeClasaNoua.Trim()}'");

                NumeClasaNoua = string.Empty;
                IncarcaClase();
                IncarcaIstoric();
            }
            else MessageBox.Show("Completează numele clasei!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void StergeClasa(object? parameter)
        {
            if (parameter is Clasa clasa)
            {
                if (MessageBox.Show($"Sigur ștergi clasa {clasa.Nume}?", "Confirmare", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _clasaRepository.StergeClasa(clasa.Id);
                    _istoricRepository.AdaugaActiune("Administrator", $"A șters clasa '{clasa.Nume}'");
                    IncarcaClase();
                    IncarcaIstoric();
                }
            }
        }

        // --------------------------- MODUL ELEVI ---------------------------
        private void IncarcaElevi()
        {
            _totiElevii = _elevRepository.ObtineTotiElevii();
            AplicaFiltreSiSortareElevi();
        }

        private void AplicaFiltreSiSortareElevi()
        {
            var rezultate = _totiElevii.AsEnumerable();
            if (!string.IsNullOrEmpty(FiltruClasaSelectat) && FiltruClasaSelectat != "Toate") rezultate = rezultate.Where(e => e.NumeClasa == FiltruClasaSelectat);
            if (SortareAlfabeticaElevi) rezultate = rezultate.OrderBy(e => e.Nume).ThenBy(e => e.Prenume);
            else rezultate = rezultate.OrderBy(e => e.Id);

            ListaElevi.Clear();
            foreach (var e in rezultate) ListaElevi.Add(e);
        }

        private void AdaugaElev(object? parameter)
        {
            if (!string.IsNullOrWhiteSpace(NumeElevNou) && !string.IsNullOrWhiteSpace(PrenumeElevNou) && ClasaSelectata != null && ContSelectat != null)
            {
                var elevNou = new Elev { Nume = NumeElevNou, Prenume = PrenumeElevNou, IdClasa = ClasaSelectata.Id, IdUtilizator = ContSelectat.Id };
                _elevRepository.AdaugaElev(elevNou);

                _istoricRepository.AdaugaActiune("Administrator", $"L-a înmatriculat pe elevul '{NumeElevNou} {PrenumeElevNou}' în clasa {ClasaSelectata.Nume}");

                NumeElevNou = string.Empty; PrenumeElevNou = string.Empty; ClasaSelectata = null; ContSelectat = null;
                IncarcaElevi();
                IncarcaIstoric();
            }
            else MessageBox.Show("Completează Nume, Prenume și alege o clasă și un cont asociat!", "Date incomplete", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void StergeElev(object? parameter)
        {
            if (parameter is Elev elev)
            {
                if (MessageBox.Show($"Sigur ștergi elevul {elev.Nume} {elev.Prenume}? Toate notele lui se vor șterge automat!", "Confirmare", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    _elevRepository.StergeElev(elev.Id);
                    _istoricRepository.AdaugaActiune("Administrator", $"A șters definitiv elevul '{elev.Nume} {elev.Prenume}' (Clasa {elev.NumeClasa})");
                    IncarcaElevi();
                    IncarcaIstoric();
                }
            }
        }

        // --------------------------- DECONECTARE ---------------------------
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