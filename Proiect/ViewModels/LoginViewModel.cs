using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Proiect.DataAccess;
using Proiect.Models;
using Proiect.Views;

namespace Proiect.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        // ===================== DEPENDINȚE =====================

        // Instanțiem repository-ul pentru a putea interoga baza de date la login
        private readonly UtilizatorRepository _repository = new UtilizatorRepository();
        public event PropertyChangedEventHandler? PropertyChanged;

        // ===================== PROPRIETĂȚI BINDING (UI) =====================

        private string username = string.Empty;
        public string Username
        {
            get => username;
            set
            {
                username = value;
                OnPropertyChanged(nameof(Username));
                // Re-evaluăm automat dacă butonul de Login se aprinde (dacă s-a scris ceva)
                ((RelayCommand)LoginCommand).Refresh();
            }
        }

        private string mesajEroare = string.Empty;
        /// Afișează mesaje roșii de eroare în interfață dacă datele introduse sunt greșite.
        public string MesajEroare
        {
            get => mesajEroare;
            set { mesajEroare = value; OnPropertyChanged(nameof(MesajEroare)); }
        }

        // ===================== COMENZI =====================

        public ICommand LoginCommand { get; }

        // ===================== CONSTRUCTOR =====================

        public LoginViewModel()
        {
            // Legăm comanda butonului de funcția de validare și specificăm condiția în care butonul este activ
            LoginCommand = new RelayCommand(VerificaAutentificarea, PoateFaceLogin);
        }

        // ===================== LOGICĂ DE BUSINESS =====================

        /// Butonul de Login este activ (se poate da click) doar dacă utilizatorul a completat un Username.
        private bool PoateFaceLogin(object? obj)
        {
            return !string.IsNullOrWhiteSpace(Username);
        }

        /// Funcția principală de securitate și rutare a aplicației.
        private void VerificaAutentificarea(object? parameter)
        {
            // 1. SECURITATE: Preluăm parola în siguranță direct din controlul vizual PasswordBox.
            // Nu o stocăm ca variabilă de tip string în ViewModel pentru a preveni interceptarea ei din memorie.
            var passwordBox = parameter as PasswordBox;
            if (passwordBox == null) return;

            string parola = passwordBox.Password;

            // 2. Cerem bazei de date să verifice dacă perechea Username-Parolă există și este corectă
            Utilizator? userGasit = _repository.VerificaLogin(Username, parola);

            if (userGasit != null)
            {
                // 3. Login cu succes! Curățăm eventualele mesaje de eroare anterioare
                MesajEroare = string.Empty;

                // 4. RUTARE: Deschidem fereastra potrivită în funcție de nivelul de acces (Rol)
                if (userGasit.Rol == "Administrator")
                {
                    var dashboardAdmin = new DashboardAdminView(Username);
                    dashboardAdmin.Show();
                }
                else if (userGasit.Rol == "Profesor")
                {
                    var dashboard = new DashboardProfesorView(Username);
                    dashboard.Show();
                }
                else if (userGasit.Rol == "Elev")
                {
                    var dashboardElev = new DashboardElevView(userGasit.Id);
                    dashboardElev.Show();
                }
                else
                {
                    MesajEroare = "Contul tău are un rol invalid. Contactează administratorul!";
                    return; // Oprim execuția aici dacă rolul e defect
                }

                // 5. Închidem fereastra curentă de Login, deoarece am navigat mai departe cu succes
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is LoginView)
                    {
                        window.Close();
                        break;
                    }
                }
            }
            else
            {
                // 6. EȘEC: Dacă `userGasit` este null, datele au fost introduse greșit
                MesajEroare = "Nume de utilizator sau parolă incorectă!";
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}