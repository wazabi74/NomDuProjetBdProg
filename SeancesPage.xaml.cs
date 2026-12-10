using Microsoft.UI;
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
    public sealed partial class SeancesPage : Page
    {
        public SeancesPage()
        {
            InitializeComponent();
            lvSeances.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeSeances;
            Loaded += Page_Loaded;
        }
        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await SingletonCentreDeLoisire.getInstance().chargerSeances();
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Erreur de chargement : " + ex.Message;
            }
        }

        private async void btnRechercher_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtErreur.Text = "";
                if (string.IsNullOrWhiteSpace(txtRechercheLieu.Text))
                {
                    await SingletonCentreDeLoisire.getInstance().chargerSeances();
                }
                else
                {
                    await SingletonCentreDeLoisire.getInstance().rechercheSeancesParLieu(txtRechercheLieu.Text.Trim());
                }
                if (SingletonCentreDeLoisire.getInstance().ListeSeances.Count == 0)
                {
                    txtErreur.Foreground = new SolidColorBrush(Colors.Gray);
                    txtErreur.Text = "Aucune séance trouvée.";
                }
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Erreur lors de la recherche : " + ex.Message;
            }
        }

        private void btnAjoutSeance_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AjoutSeancePage));
        }

        private async void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtRechercheLieu.Text = "";
                txtErreur.Text = "";
                await SingletonCentreDeLoisire.getInstance().chargerSeances();
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Erreur lors de l'actualisation : " + ex.Message;
            }
        }

        private async void btnSupprimerSeance_Click(object sender, RoutedEventArgs e)
        {
            txtErreur.Text = "";
            Seance seance = (Seance)((Button)sender).DataContext;
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer une séance",
                Content = "Voulez-vous vraiment supprimer la séance #" + seance.Id_se + " ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };
            ContentDialogResult resultat = await dialogue.ShowAsync();
            if (resultat == ContentDialogResult.Primary)
            {
                try
                {
                    await SingletonCentreDeLoisire.getInstance().supprimerSeances(seance.Id_se);
                    txtErreur.Foreground = new SolidColorBrush(Colors.Green);
                    txtErreur.Text = "La séance a été supprimée.";
                }
                catch (Exception ex)
                {
                    txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                    txtErreur.Text = "Erreur lors de la suppression : " + ex.Message;
                }
            }
        }

        private void btnDetailsSeance_Click(object sender, RoutedEventArgs e)
        {
            Seance seance = (Seance)((Button)sender).DataContext;
            Frame.Navigate(typeof(DetailsSeancePage), seance);
        }

        private void btnModifierSeance_Click(object sender, RoutedEventArgs e)
        {
            Seance seance = (Seance)((Button)sender).DataContext;
            Frame.Navigate(typeof(ModifierSeancePage), seance);
        }
    }
}
