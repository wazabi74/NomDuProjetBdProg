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

namespace NomDuProjetBdProg;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class PageAdherent : Page
{
    public PageAdherent()
    {
        InitializeComponent();
        lvAdherents.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeAdherents;
        Loaded += Page_Loaded;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await SingletonCentreDeLoisire.getInstance().chargerAdherents();
        }
        catch (Exception ex)
        {
            txtErreur.Foreground = new SolidColorBrush(Colors.Red);
            txtErreur.Text = "Erreur de chargement : " + ex.Message;
        }
        
    }

    private void btnDetailsAdherent_Click(object sender, RoutedEventArgs e)
    {
        Adherent adherent = (Adherent)((Button)sender).DataContext;
        Frame.Navigate(typeof(DetailsAdherentPage), adherent);
    }

    private void btnModifierAdherent_Click(object sender, RoutedEventArgs e)
    {
        Adherent adherent = (Adherent)((Button)sender).DataContext;
        Frame.Navigate(typeof(ModifierAdherentPage), adherent);
    }

    private async void btnSupprimerAdherent_Click(object sender, RoutedEventArgs e)
    {
        ContentDialog dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = "Supprimer un adhérent",
            Content = "Voulez-vous vraiment supprimer cet adhérent ?",
            PrimaryButtonText = "Supprimer",
            CloseButtonText = "Annuler",
            DefaultButton = ContentDialogButton.Close
        };

        ContentDialogResult resultat = await dialog.ShowAsync();

        if (resultat == ContentDialogResult.Primary)
        {
            Button button = sender as Button;
            Adherent adherent = button.DataContext as Adherent;

            if (adherent != null)
            {
                await SingletonCentreDeLoisire.getInstance().supprimerAdherent(adherent.Id_ad);
            }
        }
    }

    private void btnAjoutAdherent_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(AjoutAdherentPage));
    }
}
