using System;
using System.Windows.Input;

namespace Proiect.ViewModels
{
    /// O clasă utilitară standard în arhitectura MVVM.
    /// Transformă metodele noastre (ex: AdaugaElev) în "Comenzi" pe care le putem lega (bind) direct de butoanele din interfața WPF.
    public class RelayCommand : ICommand
    {
        // ===================== CÂMPURI PRIVATE =====================

        // Ce trebuie să facă butonul efectiv când este apăsat (Acțiunea principală)
        private readonly Action<object?> _execute;

        // O funcție opțională care verifică dacă butonul ar trebui să fie activ sau gri/dezactivat (Condiția)
        private readonly Func<object?, bool>? _canExecute;

        // Eveniment obligatoriu din interfața ICommand care anunță ecranul (WPF) atunci când starea de "activ/inactiv" a unui buton s-a schimbat
        public event EventHandler? CanExecuteChanged;

        // ===================== CONSTRUCTOR =====================

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            // Acțiunea este obligatorie (un buton trebuie să facă ceva), condiția este opțională
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // ===================== METODE (ICommand) =====================

        /// Verifică dacă comanda poate fi rulată în momentul de față.
        /// Dacă nu am oferit o funcție de verificare la creare, butonul va fi mereu activ (returnează implicit 'true').
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        /// Execută logica propriu-zisă a comenzii (rulează codul metodei atașate).
        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        // ===================== RUTINE EXTRA =====================

        /// <summary>
        /// Metodă ajutătoare pentru a forța manual interfața să verifice din nou dacă butonul trebuie activat sau nu.
        /// (Ex: O folosim în LoginViewModel ca să "aprindem" butonul de Login imediat ce elevul a tastat ceva).
        /// </summary>
        public void Refresh()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}