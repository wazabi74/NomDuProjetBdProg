using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        //Connexion et Déconexion
        private void PageConnection_Click(object sender, RoutedEventArgs e)
        {

        }

        private void PageDéconnexion_Click(object sender, RoutedEventArgs e)
        {

        }

        //Statistiques
        private void PageStatistiques_Click(object sender, RoutedEventArgs e)
        {
            //• Le nombre de séances le plus élevé
            //• Le prix moyen par activité pour chaque participant  
            //• Les notes d’appréciation pour chaque activité  
            //• La moyenne des notes d’appréciations pour toutes les activités
            //• Le nombre de participants pour chaque activité
            //• Le nombre de participants moyen pour chaque mois
        }

        //Activitées
        private void PageAjoutActivite_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType != typeof(AjoutActiviteePage))
            {
                MainFrameCentreDeLoisire.Navigate(typeof(AjoutActiviteePage));
            }
        }

        private void PageActivite_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType != typeof(ActiviteesPage))
            {
                MainFrameCentreDeLoisire.Navigate(typeof(ActiviteesPage));
            }
        }
        private void PageActivitePublique_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType != typeof(ActiviteesPubliquePage))
            {
                MainFrameCentreDeLoisire.Navigate(typeof(ActiviteesPubliquePage));
            }
        }
        
        //TypeActivitées
        private void PageTypeActivite_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType != typeof(TypeActiviteesPage))
            {
                MainFrameCentreDeLoisire.Navigate(typeof(TypeActiviteesPage));
            }
        }

        //Séances
        private void PageAjoutSeance_Click(object sender, RoutedEventArgs e)
        {

        }

        private void PageSeance_Click(object sender, RoutedEventArgs e)
        {

        }

        //Adhérents
        private void PageAjoutAdherent_Click(object sender, RoutedEventArgs e)
        {

        }

        private void PageAdherent_Click(object sender, RoutedEventArgs e)
        {

        }

        //AjoutAdmins
        private void AjoutAdministrateur_Click(object sender, RoutedEventArgs e)
        {

        }

        //Exportations
        private void ExporterListAdherents_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ExporterListActivitees_Click(object sender, RoutedEventArgs e)
        {

        }

        
    }
}
