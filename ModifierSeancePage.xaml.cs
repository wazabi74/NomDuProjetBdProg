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
    public sealed partial class ModifierSeancePage : Page
    {
        Seance seanceActuelle;
        public ModifierSeancePage()
        {
            InitializeComponent();
            cmbActivite.ItemsSource = SingletonCentreDeLoisire.getInstance().ListeActivites;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            seanceActuelle = (Seance)e.Parameter;
            txtLieu.Text = seanceActuelle.Lieu;
            txtCapacite.Value = seanceActuelle.Capacite;
            dateDebut.Date = seanceActuelle.Datetime_start;
            heureDebut.Time = seanceActuelle.Datetime_start.TimeOfDay;
            dateFin.Date = seanceActuelle.Datetime_end;
            heureFin.Time = seanceActuelle.Datetime_end.TimeOfDay;
            foreach (Activite activite in cmbActivite.Items)
            {
                if (activite.Id_ac == seanceActuelle.Id_activity)
                {
                    cmbActivite.SelectedItem = activite;
                    break;
                }
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private async void btnModifierSeance_Click(object sender, RoutedEventArgs e)
        {
            //valeurs
            txtErreur.Text = "";
            Activite activite = (Activite)cmbActivite.SelectedItem;
            DateTime datetimeStart = dateDebut.Date.Date + heureDebut.Time;
            DateTime datetimeEnd = dateFin.Date.Date + heureFin.Time;
            int capacite = (int)txtCapacite.Value;
            //vérifications
            if (cmbActivite.SelectedItem == null || string.IsNullOrWhiteSpace(txtLieu.Text) || 
                double.IsNaN(txtCapacite.Value) || txtCapacite.Value < 1 ||
                txtCapacite.Value != Math.Truncate(txtCapacite.Value) || txtCapacite.Value > 999999 || 
                datetimeEnd <= datetimeStart)
            {
                txtErreur.Text = "Veuillez correctement remplir tous les champs.";
                return;
            }
            try
            {
                Seance nouvelleSeance = new Seance {Id_se = seanceActuelle.Id_se, Id_activity = activite.Id_ac, Lieu = txtLieu.Text.Trim(), Datetime_start = datetimeStart, Datetime_end = datetimeEnd, Capacite = capacite};
                await SingletonCentreDeLoisire.getInstance().modifierSeance(nouvelleSeance);
                txtErreur.Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush( Microsoft.UI.Colors.Green);
                txtErreur.Text = "La séance a été modifiée avec succès !";
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Erreur lors de la modification : " + ex.Message;
            }
        }
    }
}
