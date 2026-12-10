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
    public sealed partial class TypeActiviteesPage : Page
    {
        public TypeActiviteesPage()
        {
            InitializeComponent();
            lvTypeActivite.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeTypeActivites;
            Loaded += Page_Loaded;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await SingletonCentreDeLoisire.getInstance().chargerTypeActivites();
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Erreur de chargement : " + ex.Message;
            }
        }

        private void btnAjoutType_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AjoutTypeActiviteePage));
        }

        private void btnModifierType_Click(object sender, RoutedEventArgs e)
        {
            TypeActivite typeActivite = (TypeActivite)((Button)sender).DataContext;
            Frame.Navigate(typeof(ModifierTypeActiviteePage), typeActivite);
        }

        private async void btnSupprimerType_Click(object sender, RoutedEventArgs e)
        {
            txtErreur.Text = "";
            TypeActivite typeActivite = (TypeActivite)((Button)sender).DataContext;
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer le type",
                Content = "Voulez-vous supprimer le type " + typeActivite.Nom + " ?",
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
                    await SingletonCentreDeLoisire.getInstance().supprimerTypeActivite(typeActivite.Nom);
                    txtErreur.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Colors.Green);
                    txtErreur.Text = "Le type a été supprimé.";
                }
                catch (Exception ex)
                {
                    txtErreur.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Colors.Red);
                    txtErreur.Text = "Erreur : impossible de supprimer ce type d'activité." + ex.Message;
                }
            }
        }
    }
}
