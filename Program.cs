using MonProjetGotika.Connection;
using MonProjetGotika.Tools.Session;
using MySql.Data.MySqlClient;
using System;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MonProjetGotika
{
    static class Program
    {
        public static MySqlConnection connexion; // Ajout de la variable de connexion

        [STAThread] //L'attribut [STAThread] est utilisé dans les applications Windows Forms pour spécifier que le modèle d'exécution de l'application doit être en mode STA (Single-Threaded Apartment). Cela garantit que toutes les interactions avec les contrôles et les éléments de l'interface utilisateur se font depuis le thread principal de l'application, ce qui permet d'éviter les problèmes de concurrence et de maintenir la stabilité de l'interface utilisateur. En résumé, [STAThread] est utilisé pour configurer le mode d'exécution de l'application Windows Forms afin de garantir le bon fonctionnement de l'interface utilisateur.
        static void Main()
        {
            Application.EnableVisualStyles(); // Activer les styles visuels de l'application Windows Forms
            Application.SetCompatibleTextRenderingDefault(false); // Désactiver le rendu du texte compatible par défaut

            try
            {
                // Initialisation de la connexionDb pour gérer la connexion à la base de données
                DatabaseConnection.Connexion.Open();

                // Créer l'objet PageConnexion et le passer à la méthode Application.Run pour démarrer l'application
                Application.Run(new Form_Connexion());
            }
            catch (MySqlException ex)
            {
                // Gérer l'exception et afficher un message d'erreur approprié dans une MessageBox
                MessageBox.Show($"Erreur de connexion à la base de données : {ex.Message}", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Gérer toutes les autres exceptions et afficher un message d'erreur générique dans une MessageBox
                MessageBox.Show($"Une erreur s'est produite : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Application.ApplicationExit += Application_ApplicationExit; // Ajoutez le gestionnaire d'événements pour l'événement ApplicationExit
        }

        private static void Application_ApplicationExit(object sender, EventArgs e)
        {
            // Vider la session lorsque le programme se termine
            Session.ClearUser();
            // Fermer la connexion à la base de données lorsque le programme se termine
            DatabaseConnection.Connexion.Close();
           
        }
    }
}
