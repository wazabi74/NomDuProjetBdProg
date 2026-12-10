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
    public sealed partial class ModifierAdherentPage : Page
    {
        public ModifierAdherentPage()
        {
            InitializeComponent();
            cmbAdherent.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeAdherents;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            cmbAdherent.SelectedItem = (Adherent)e.Parameter;
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {

        }

        private void cmbAdherent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbAdherent.SelectedItem != null)
            {
                Adherent adherent = (Adherent)cmbAdherent.SelectedItem;

                txtNumeroId.Text = adherent.Numero_id;
                txtNom.Text = adherent.Nom;
                txtPrenom.Text = adherent.Prenom;
                txtAdresse.Text = adherent.Adresse;
                dateNaissance.Date = new DateTimeOffset(adherent.DateNaissance);
            }
        }

        private async void btnModifier_Click_1(object sender, RoutedEventArgs e)
        {
            txtErreur.Text = "";
            txtErreur.Foreground = new SolidColorBrush(Colors.Red);
            // Vérifications
            if (cmbAdherent.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtNumeroId.Text) ||
                string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtAdresse.Text) ||
                dateNaissance.Date.Date >= DateTime.Now.Date)
            {
                txtErreur.Text = "Erreur de modification : veuillez vérifier les informations saisies.";
                return;
            }
            try
            {
                Adherent adherent = (Adherent)cmbAdherent.SelectedItem;
                Adherent adherentModifie = new Adherent { Id_ad = adherent.Id_ad, Numero_id = txtNumeroId.Text.Trim(), Nom = txtNom.Text.Trim(), Prenom = txtPrenom.Text.Trim(), Adresse = txtAdresse.Text.Trim(), DateNaissance = dateNaissance.Date.DateTime, Admin = adherent.Admin };
                await SingletonCentreDeLoisire.getInstance().modifierAdherent(adherentModifie);
                txtErreur.Foreground = new SolidColorBrush(Colors.Green);
                txtErreur.Text = "L'adhérent a été modifié avec succès !";
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Erreur lors de la modification : " + ex.Message;
            }
        }
    }
}
