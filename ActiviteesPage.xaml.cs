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
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ActiviteesPage : Page
    {
        public ActiviteesPage()
        {
            InitializeComponent();
            lvActivites.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeActivites;
            Loaded += Page_Loaded;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await SingletonCentreDeLoisire.getInstance().chargerParticipations();
                await SingletonCentreDeLoisire.getInstance().chargerActivites();
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Erreur de chargement : " + ex.Message;
            }
            
        } 
        private async void btnSupprimerActivitee_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = "Supprimer une activité",
                Content = "Voulez-vous vraiment supprimer cette activité ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };
            ContentDialogResult resultat = await dialog.ShowAsync();
            if (resultat == ContentDialogResult.Primary)
            {
                Button button = sender as Button;
                Activite activite = button.DataContext as Activite;
                if (activite != null)
                {
                    SingletonCentreDeLoisire.getInstance().supprimerActivite(activite.Id_ac);
                }
            }
        }

        private void btnDetailsActivitee_Click(object sender, RoutedEventArgs e)
        {
            Activite activite = (Activite)((Button)sender).DataContext;
            Frame.Navigate(typeof(DetailsActiviteePage), activite);
        }

        private void btnModifierActivitee_Click(object sender, RoutedEventArgs e)
        {
            Activite activite = (Activite)((Button)sender).DataContext;
            Frame.Navigate(typeof(ModifierActiviteePage), activite);
        }

        private void btnAjoutActivite_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AjoutActiviteePage));
        }
    }
}
