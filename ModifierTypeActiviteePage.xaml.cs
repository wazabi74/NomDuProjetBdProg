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
    public sealed partial class ModifierTypeActiviteePage : Page
    {
        private TypeActivite typeActivite;
        public ModifierTypeActiviteePage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            typeActivite = (TypeActivite)e.Parameter;
            txtNom.Text = typeActivite.Nom;
        }

        private async void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            txtErreur.Text = "";
            txtErreur.Foreground = new SolidColorBrush(Colors.Red);
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                txtErreur.Text = "Erreur : veuillez entrer un nom.";
                return;
            }
            //  if (SingletonCentreDeLoisire.getInstance().ListeTypeActivites.Any(t => t.Nom.Equals(txtNom.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            // trouver comment faire sur https://stackoverflow.com/questions/6371150/comparing-two-strings-ignoring-case-in-c-sharp
            // et sur https://stackoverflow.com/questions/2749662/string-comparison-invariantcultureignorecase-vs-ordinalignorecase
            // Réponse de Guffa 1/5/2010 à 11:05 :
            // OrdinalIgnoreCase compares the character codes without cultural aspects.
            // This is good for exact comparisons, like login names, but not for sorting strings with unusual characters like é or ö.
            // This is also faster because there are no extra rules to apply before comparing.
            if (SingletonCentreDeLoisire.getInstance().ListeTypeActivites.Any(t => t.Nom.Equals(txtNom.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                    && t.Nom != typeActivite.Nom))
            {
                txtErreur.Text = "Erreur : ce type existe déjà.";
                return;
            }
            try
            {
                await SingletonCentreDeLoisire.getInstance().modifierTypeActivites(typeActivite.Nom, txtNom.Text.Trim());
                typeActivite.Nom = txtNom.Text.Trim();
                txtErreur.Foreground = new SolidColorBrush(Colors.Green);
                txtErreur.Text = "Le type a été modifié avec succès !";
            }
            catch
            {
                txtErreur.Text = "Erreur lors de la modification du type d'activité.";
            }
        }
    }
}
