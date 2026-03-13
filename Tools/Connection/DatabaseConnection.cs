using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace MonProjetGotika.Connection
{
    public static class DatabaseConnection
    {
        #region Variables de connexion

        // Connexion à la base de données MySQL
        private static MySqlConnection _Connection;
        private static string server = "*************";        // Serveur MySQL
        private static string database = "**********";           // Nom de la base de données
        private static string username = "******************";   // Nom d'utilisateur MySQL
        private static string password = "********************";     // Mot de passe MySQL

        #endregion

        #region Connexion à la base de données

        // Propriété pour obtenir la connexion à la base de données
        public static MySqlConnection Connexion
        {
            get
            {
                if (_Connection == null)
                {
                    // Chaîne de connexion MySQL
                    string connetionString = $"Server={server};Database={database};Uid={username};Pwd={password};";

                    try
                    {
                        // Crée une nouvelle instance de MySqlConnection en utilisant la chaîne de connexion
                        _Connection = new MySqlConnection(connetionString);
                    }
                    catch (MySqlException ex)
                    {
                        // Gérer l'exception et afficher un message d'erreur approprié dans une MessageBox
                        MessageBox.Show($"Erreur de connexion à la base de données : {ex.Message}", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _Connection = null; // Réinitialiser la connexion en cas d'erreur
                    }
                    catch (Exception ex)
                    {
                        // Gérer toutes les autres exceptions et afficher un message d'erreur générique dans une MessageBox
                        MessageBox.Show($"Erreur lors de la connexion à la base de données : {ex.Message}", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _Connection = null; // Réinitialiser la connexion en cas d'erreur
                    }
                }

                // Renvoie la valeur actuelle de la variable _Connection. Cela permet d'obtenir la connexion à la base de données déjà établie lorsque la propriété Connexion est utilisée.
                return _Connection;
            }
        }

        #endregion
    }
}
