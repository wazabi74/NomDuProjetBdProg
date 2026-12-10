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
    public sealed partial class AjoutSeancePage : Page
    {
        public AjoutSeancePage()
        {
            InitializeComponent();
            DateTime maintenant = DateTime.Now;
            dateDebut.Date = maintenant;
            dateFin.Date = maintenant;
            heureDebut.Time = maintenant.TimeOfDay;
            heureFin.Time = maintenant.AddHours(1).TimeOfDay;
            Page_Loaded();
        }

        private async void Page_Loaded()
        {
            try
            {
                txtErreur.Text = "";
                cmbActivite.ItemsSource = await SingletonCentreDeLoisire.getInstance().chargerActivitesPourSeance();
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Erreur de chargement des activités : " + ex.Message;
            }
        }

        private async void btnAjouterSeance_Click(object sender, RoutedEventArgs e)
        {
            txtErreur.Text = "";
            // Récupération des valeurs
            Activite activite = (Activite)cmbActivite.SelectedItem;
            int capacite = (int)txtCapacite.Value;
            DateTime datetimeStart = dateDebut.Date.Date + heureDebut.Time;
            DateTime datetimeEnd = dateFin.Date.Date + heureFin.Time;
            // Vérification des champs
            if (cmbActivite.SelectedItem == null || string.IsNullOrWhiteSpace(txtLieu.Text) ||
                double.IsNaN(txtCapacite.Value) || txtCapacite.Value < 1 ||
                txtCapacite.Value != Math.Truncate(txtCapacite.Value) ||
                txtCapacite.Value > 999999 || datetimeEnd <= datetimeStart)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);
                txtErreur.Text = "Veuillez remplir correctement tous les champs.";
                return;
            }
            try
            {
                await SingletonCentreDeLoisire.getInstance().ajouterSeance( activite.Id_ac, txtLieu.Text.Trim(), datetimeStart, datetimeEnd, capacite );
                txtErreur.Foreground = new SolidColorBrush(Colors.Green);
                txtErreur.Text = "La séance a été ajoutée avec succès !";
                // Réinitialisation des champs
                cmbActivite.SelectedIndex = -1;
                txtLieu.Text = "";
                txtCapacite.Value = 1;
                DateTime maintenant = DateTime.Now;
                dateDebut.Date = maintenant;
                dateFin.Date = maintenant;
                heureDebut.Time = maintenant.TimeOfDay;
                heureFin.Time = maintenant.AddHours(1).TimeOfDay;
            }
            catch (Exception ex)
            {
                txtErreur.Foreground = new SolidColorBrush(Colors.Red);

                txtErreur.Text = "Erreur lors de l'ajout : " + ex.Message;
            }
        }
    }
}
