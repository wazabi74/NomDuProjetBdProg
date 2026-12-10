using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySqlX.XDevAPI;
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
            MainFrameCentreDeLoisire.Navigate(typeof(ActiviteesPubliquePage));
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
        private void PageSeance_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType != typeof(SeancesPage))
            {
                MainFrameCentreDeLoisire.Navigate(typeof(SeancesPage));
            }
        }

        //Adhérents
        private void PageAdherent_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType != typeof(PageAdherent))
            {
                MainFrameCentreDeLoisire.Navigate(typeof(PageAdherent));
            }
        }

        //Exportations
        private async void ExporterListAdherents_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType == typeof(PageAdherent))
            {
                var picker = new Windows.Storage.Pickers.FileSavePicker();
                var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);
                picker.SuggestedFileName = "listDesOrdinateurs";
                picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });
                Windows.Storage.StorageFile monFichier = await picker.PickSaveFileAsync();
                if (monFichier != null)
                {
                    List<Adherent> listExport = new List<Adherent>();
                    foreach (Adherent adherent in SingletonCentreDeLoisire.getInstance().ListeAdherents)
                    {
                        listExport.Add(adherent);
                    }
                    List<string> lignesCSV = new List<string>();
                    lignesCSV.Add("Id_ad, Numero_id, Nom, Prenom, Adresse, DateNaissance, Age");
                    foreach (Adherent adherent in listExport)
                    {
                        string ligne = string.Join(",",
                            adherent.Id_ad,
                            adherent.Numero_id,
                            adherent.Nom,
                            adherent.Prenom,
                            adherent.Adresse,
                            adherent.DateNaissance,
                            adherent.Age
                        );
                        lignesCSV.Add(ligne);
                    }
                }
            }
        }

        private async void ExporterListActivitees_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType == typeof(ActiviteesPage))
            {
                var picker = new Windows.Storage.Pickers.FileSavePicker();
                var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);
                picker.SuggestedFileName = "listDesOrdinateurs";
                picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });
                Windows.Storage.StorageFile monFichier = await picker.PickSaveFileAsync();
                if (monFichier != null)
                {
                    List<Activite> listExport = new List<Activite>();
                    foreach (Activite activite in SingletonCentreDeLoisire.getInstance().ListeActivites)
                    {
                        listExport.Add(activite);
                    }
                    List<string> lignesCSV = new List<string>();
                    lignesCSV.Add("Id_ac, Nom, Details, Image, MoyenneAppreciation, NombreEvaluations, Type, Cout_organisation_client, Prix_vente_participation, Capacite_par_defaut, Lieu_par_defaut, Seances");
                    foreach (Activite activite in listExport)
                    {
                        string ligne = string.Join(",",
                            activite.Id_ac,
                            activite.Nom,
                            activite.Details,
                            activite.Image,
                            activite.MoyenneAppreciation,
                            activite.NombreEvaluations,
                            activite.Type,
                            activite.Cout_organisation_client,
                            activite.Prix_vente_participation,
                            activite.Capacite_par_defaut,
                            activite.Lieu_par_defaut,
                            activite.Seances
                        );
                        lignesCSV.Add(ligne);
                    }
                }
            } 
        }

        private void PageAjoutAdministrateur_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrameCentreDeLoisire.CurrentSourcePageType != typeof(TypeActiviteesPage))
            {
                MainFrameCentreDeLoisire.Navigate(typeof(TypeActiviteesPage));
            }
        }
    }
}
