using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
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
    public sealed partial class AjoutActiviteePage : Page
    {
        public AjoutActiviteePage()
        {
            InitializeComponent();
            cmbTypeActivite.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeTypeActivites;
        }

        private async void btnAjouterActivite_Click(object sender, RoutedEventArgs e)
        {
            // Valeurs
            decimal cout = (decimal)txtCoutOrganisation.Value;
            decimal prix = (decimal)txtPrixParticipation.Value;
            TypeActivite type = (TypeActivite)cmbTypeActivite.SelectedItem;
            int capacite = (int)txtCapacite.Value;
            string image = txtImage.Text.Trim();
            // Vérifications
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtDetails.Text) ||
                cmbTypeActivite.SelectedItem == null || string.IsNullOrWhiteSpace(txtCoutOrganisation.Text) ||
                string.IsNullOrWhiteSpace(txtPrixParticipation.Text) || string.IsNullOrWhiteSpace(txtCapacite.Text) ||
                string.IsNullOrWhiteSpace(txtLieu.Text) || string.IsNullOrWhiteSpace(image) ||
                double.IsNaN(txtCoutOrganisation.Value) || double.IsNaN(txtPrixParticipation.Value) ||
                double.IsNaN(txtCapacite.Value) || capacite <= 0 || txtCapacite.Value != capacite || 
                cout < -9999.99m || cout > 9999.99m || prix < -9999.99m || prix > 9999.99m || 
                !Uri.TryCreate(image, UriKind.Absolute, out Uri imageUri) ||
                (imageUri.Scheme != Uri.UriSchemeHttp && imageUri.Scheme != Uri.UriSchemeHttps))
            {
                txtErrorMessage.Text = "Veuillez remplir correctement tous les champs.";
                txtErrorMessage.Foreground = new SolidColorBrush(Colors.Red);
                return;
            }
            try
            {
                await SingletonCentreDeLoisire.getInstance().ajouterActivite( txtNom.Text.Trim(), txtDetails.Text.Trim(), type, image, cout, prix, capacite, txtLieu.Text.Trim() );
                txtErrorMessage.Text = "L'activité a été ajoutée avec succès !";
                txtErrorMessage.Foreground = new SolidColorBrush(Colors.Green);
                // Réinitialiser les champs
                txtNom.Text = "";
                txtDetails.Text = "";
                cmbTypeActivite.SelectedIndex = -1;
                txtImage.Text = "";
                imgApercu.Source = null;
                txtCoutOrganisation.Value = 0;
                txtPrixParticipation.Value = 0;
                txtCapacite.Value = 1;
                txtLieu.Text = "";
            }
            catch (Exception ex)
            {
                txtErrorMessage.Text = "Erreur lors de l'ajout : " + ex.Message;
                txtErrorMessage.Foreground = new SolidColorBrush(Colors.Red);
            }
        }

        private void txtImage_TextChanged(object sender, TextChangedEventArgs e)
        {
            try {
                if (Uri.TryCreate(txtImage.Text, UriKind.Absolute, out Uri uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)) {
                    imgApercu.Source = new BitmapImage(uri);
                } else {
                    imgApercu.Source = null;
                }
            } catch {
                imgApercu.Source = null;
            }
        }
    }
}
