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
    public sealed partial class AjoutAdherentPage : Page
    {
        public AjoutAdherentPage()
        {
            InitializeComponent();
        }

        private async void btnAjouterAdherent_Click(object sender, RoutedEventArgs e)
        {
            // Valeurs
            string numeroId = txtNumeroId.Text.Trim();
            string nom = txtNom.Text.Trim();
            string prenom = txtPrenom.Text.Trim();
            string adresse = txtAdresse.Text.Trim();
            DateTime dateNaissance = dpDateNaissance.Date.DateTime;
            bool admin = chkAdmin.IsChecked ?? false;
            // Vérifications
            if (string.IsNullOrWhiteSpace(numeroId) ||
                string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(prenom) ||
                string.IsNullOrWhiteSpace(adresse) ||
                dateNaissance.Date >= DateTime.Now.Date)
            {
                txtErrorMessage.Text = "Veuillez remplir correctement tous les champs. La date de naissance doit être antérieure à aujourd'hui.";
                txtErrorMessage.Foreground = new SolidColorBrush(Colors.Red);
                return;
            }
            try
            {
                await SingletonCentreDeLoisire.getInstance().ajouterAdherent( numeroId, nom, prenom, adresse, dateNaissance, admin );
                txtErrorMessage.Text = "L'adhérent a été ajouté avec succès !";
                txtErrorMessage.Foreground = new SolidColorBrush(Colors.Green);
                // Réinitialiser les champs
                txtNumeroId.Text = "";
                txtNom.Text = "";
                txtPrenom.Text = "";
                txtAdresse.Text = "";
                dpDateNaissance.Date = DateTimeOffset.Now;
                chkAdmin.IsChecked = false;
            }
            catch (Exception ex)
            {
                txtErrorMessage.Text = "Erreur lors de l'ajout : " + ex.Message;
                txtErrorMessage.Foreground = new SolidColorBrush(Colors.Red);
            }
        }
    }
}
