using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace NomDuProjetBdProg
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageConnexion : Page
    {
        public PageConnexion()
        {
            InitializeComponent();
        }

        private void cbxMotDePasse_Checked(object sender, RoutedEventArgs e)
        {
            stpMotDePasse.Visibility = Visibility.Visible;
        }

        private void cbxMotDePasse_Unchecked(object sender, RoutedEventArgs e)
        {
            stpMotDePasse.Visibility = Visibility.Collapsed;
        }

        private void btnSoumettre_Click(object sender, RoutedEventArgs e)
        {
            Boolean numeroValide = false;
            Boolean mdpValide = false;

            // check le numero

            if (!numeroValide)
            {
                txtErreurNumeroMembre.Visibility = Visibility.Visible;
                txtErreurNumeroMembre.Text = "Le numéro entré est invalide.";
            }
            if (tbxNumeroMembre.Text == "")
            {
                txtErreurNumeroMembre.Visibility = Visibility.Visible;
                txtErreurNumeroMembre.Text = "Aucun numéro n'a été entré.";
            }

            if (cbxMotDePasse.IsChecked == true)
            {

                // check le mdp
                if (tbxMotDePasse.Text == "")
                {
                    txtErreurMotDePasse.Visibility = Visibility.Visible;
                    txtErreurMotDePasse.Text = "Mot de passe ne peut être vide.";
                }
                else
                {
                    mdpValide = true;
                }

                if (tbxMotDePasse.Text == "")
                {
                    txtErreurMotDePasse.Visibility = Visibility.Visible;
                    txtErreurMotDePasse.Text = "Mot de passe ne peut être vide.";
                }

            }
            else
            {
                mdpValide = true;
            }

            if (mdpValide && numeroValide)
            {
                
            }
        }
    }
}
