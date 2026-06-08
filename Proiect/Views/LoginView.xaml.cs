using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Proiect.Views
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
        }
        private void Username_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Mutăm cursorul care clipește direct în căsuța de parolă
                txtParola.Focus();

                // Îi spunem sistemului că am "rezolvat" apăsarea tastei Enter, 
                // ca să nu declanșeze automat și butonul de Login (IsDefault) din greșeală
                e.Handled = true;
            }
        }
    }
}
