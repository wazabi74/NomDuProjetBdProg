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
    public sealed partial class DetailsAdherentPage : Page
    {
        private Adherent adherent;
        public DetailsAdherentPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            adherent = (Adherent)e.Parameter;
        }

        private void btnModifierAdherent_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(ModifierAdherentPage), adherent);
        }

        private async void btnSupprimerAdherent_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer l'adhérent",
                Content = "Voulez-vous vraiment supprimer cet adhérent ?",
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
                    await SingletonCentreDeLoisire.getInstance().supprimerAdherent(adherent.Id_ad);
                    Frame.GoBack();
                }
                catch (Exception ex)
                {
                    ContentDialog erreur = new ContentDialog{ Title = "Erreur", Content = "Impossible de supprimer l'adhérent : " + ex.Message, CloseButtonText = "OK", XamlRoot = this.XamlRoot };
                    await erreur.ShowAsync();
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
