using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.WindowsAppSDK.Runtime.Packages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace NomDuProjetBdProg
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ModifierActiviteePage : Page
    {
        public ModifierActiviteePage()
        {
            InitializeComponent();
            cmbActivite.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeActivites;
            cmbType.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeTypeActivites;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            cmbActivite.SelectedItem = (Activite)e.Parameter;
        }

        private void cmbActivite_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbActivite.SelectedItem != null)
            {
                Activite activite = (Activite)cmbActivite.SelectedItem;
                txtNom.Text = activite.Nom;
                txtDetails.Text = activite.Details;
                txtLieu.Text = activite.Lieu_par_defaut;
                cmbType.SelectedItem = SingletonCentreDeLoisire.getInstance().ListeTypeActivites.FirstOrDefault(t => t.Nom == activite.Type.Nom);
                numCoutOrganisation.Value = (double)activite.Cout_organisation_client;
                numPrixVente.Value = (double)activite.Prix_vente_participation;
                numCapacite.Value = activite.Capacite_par_defaut;
            }
        }

        private async void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            txtErreur.Text = "";
            txtErreur.Foreground = new SolidColorBrush(Colors.Red);

            if (cmbActivite.SelectedItem == null || string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtDetails.Text) || 
                    string.IsNullOrWhiteSpace(txtLieu.Text) || cmbType.SelectedItem == null || double.IsNaN(numCoutOrganisation.Value) || 
                    double.IsNaN(numPrixVente.Value) || double.IsNaN(numCapacite.Value) || numCapacite.Value < 0 || 
                    numCapacite.Value > int.MaxValue || numCapacite.Value != Math.Truncate(numCapacite.Value)) {
                txtErreur.Text = "Erreur de modification : veuillez vérifier les informations saisies.";
                return;
            }
            Activite activite = (Activite)cmbActivite.SelectedItem;
            Activite activiteModifiee = new Activite
            {
                Id_ac = activite.Id_ac,
                Nom = txtNom.Text,
                Details = txtDetails.Text,
                Lieu_par_defaut = txtLieu.Text,
                Type = (TypeActivite)cmbType.SelectedItem,
                Cout_organisation_client = (decimal)numCoutOrganisation.Value,
                Prix_vente_participation = (decimal)numPrixVente.Value,
                Capacite_par_defaut = (int)numCapacite.Value
            };
            try
            {
                await SingletonCentreDeLoisire.getInstance().modifierActivite(activiteModifiee);
                txtErreur.Foreground = new SolidColorBrush(Colors.Green);
                txtErreur.Text = "L'activité a été modifiée avec succès !";
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Erreur lors de la modification : " + ex.Message;
            }
        }
    }
}
