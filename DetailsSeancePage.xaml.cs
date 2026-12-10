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
    public sealed partial class DetailsSeancePage : Page
    {
        public DetailsSeancePage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            Seance seance = (Seance)e.Parameter;
            txtIdSeance.Text = seance.Id_se.ToString();
            Activite activite = SingletonCentreDeLoisire.getInstance().ListeActivites.FirstOrDefault(a => a.Id_ac == seance.Id_activite);
            txtActivite.Text = activite != null ? activite.Nom : "Activité introuvable";
            txtLieu.Text = seance.Lieu;
            txtDebut.Text = seance.Datetime_start.ToString("dd MMMM yyyy à HH:mm");
            txtFin.Text = seance.Datetime_end.ToString("dd MMMM yyyy à HH:mm");
            txtCapacite.Text = seance.Capacite.ToString() + " participants";
        }

        private void btnRetour_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
