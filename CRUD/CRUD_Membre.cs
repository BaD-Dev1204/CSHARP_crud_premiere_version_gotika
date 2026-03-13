using MonProjetGotika.Connection; // Importer la classe de connexion au base de données
using MonProjetGotika.Models; // Importer les modèles
using MonProjetGotika.Tools.Session; // Importer les outils de session
using MySql.Data.MySqlClient; // Importer la bibliothèque MySQL
using System; // Importer le namespace System
using System.Data; // Importer le namespace System.Data
using System.Windows.Forms; // Importer le namespace System.Windows.Forms

namespace MonProjetGotika
{
    public static class CRUD_Membre
    {

        #region Login
        public static void Login(string pseudo, string mdp)
        {
            try
            {
                // Requête pour sélectionner l'id_membre, le pseudo et le statut du membre correspondant aux identifiants fournis
                using (MySqlCommand command = new MySqlCommand($"SELECT id_membre, pseudo, statut FROM membre WHERE (pseudo = @pseudo) AND (mdp = SHA1(@mdp))", DatabaseConnection.Connexion))
                {
                    //Les paramètres de la requête sont ajoutés à l'aide de la méthode Parameters.AddWithValue pour éviter les problèmes de sécurité liés aux injections SQL.
                    command.Parameters.AddWithValue("@pseudo", pseudo);
                    command.Parameters.AddWithValue("@mdp", mdp);

                    //Un objet MySqlDataReader est utilisé pour exécuter la requête et récupérer les résultats.
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        //Si la lecture du MySqlDataReader réussit (si des résultats sont retournés), les valeurs des colonnes du résultat sont extraites et utilisées pour créer un nouvel objet Membre.
                        if (reader.Read())
                        {
                            int idMembre = Convert.ToInt32(reader["id_membre"]);
                            string pseudoUser = reader["pseudo"].ToString();
                            int statut = Convert.ToInt32(reader["statut"]);

                            // Crée un nouvel objet Membre avec les valeurs récupérées de la requête
                            Membre membre = new Membre(idMembre, pseudoUser, statut);

                            // Définit l'utilisateur actuellement connecté en utilisant l'objet Membre créé
                            Session.SetUser(membre);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Gère l'exception spécifique de MySQL et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de la connexion : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Gère toutes les autres exceptions génériques et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de la connexion : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Charger profil
        public static Membre ChargerProfil(int id)
        {
            try
            {
                // Requête pour sélectionner toutes les colonnes du membre correspondant à l'id fourni
                using (MySqlCommand command = new MySqlCommand($"SELECT * FROM membre WHERE id_membre = @id", DatabaseConnection.Connexion))
                {
                    //Les paramètres de la requête sont ajoutés à l'aide de la méthode Parameters.AddWithValue pour éviter les problèmes de sécurité liés aux injections SQL.
                    command.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Assigner les valeurs des colonnes du résultat de la requête à l'objet Membre
                            Membre membre = new Membre(
                                reader["pseudo"].ToString(),
                                reader["mdp"].ToString(),
                                reader["nom"].ToString(),
                                reader["prenom"].ToString(),
                                reader["email"].ToString(),
                                reader["civilite"].ToString(),
                                reader["ville"].ToString(),
                                reader["code_postal"].ToString(),
                                reader["adresse"].ToString(),
                                Convert.ToInt32(reader["statut"])
                            );
                            return membre;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Gère l'exception spécifique de MySQL et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors du chargement du profil : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Gère toutes les autres exceptions génériques et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors du chargement du profil : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        #endregion

        #region Consultation
        public static DataTable RecupererMembres()
        {
            DataTable table = new DataTable();  // Crée une nouvelle DataTable pour stocker les résultats de la requête

            try
            {
                string requete = "SELECT id_membre, pseudo, nom, prenom, email, civilite, ville, code_postal, adresse, statut FROM membre WHERE statut = 0";
                // Requête SQL pour récupérer les membres avec un statut de 0 (exemple de filtre)

                using (MySqlCommand command = new MySqlCommand(requete, DatabaseConnection.Connexion))
                {
                    // Utilise la connexion à la base de données à partir de la classe DatabaseConnection pour créer une nouvelle commande MySqlCommand

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        // Utilise la commande MySqlCommand pour créer un nouvel adaptateur MySqlDataAdapter

                        adapter.Fill(table);
                        // Remplit la DataTable avec les résultats de la requête en utilisant l'adaptateur
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Gérer l'exception spécifique de MySQL et afficher un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de la récupération des membres : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Gérer toutes les autres exceptions génériques et afficher un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de la récupération des membres : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Retourne la DataTable contenant les résultats de la requête
            return table;
        }
        #endregion

        #region Suppression
        public static void SupprimerMembre(int idMembre)
        {
            try
            {
                // Supprimer les détails de commande associés aux commandes du membre
                using (MySqlCommand command = new MySqlCommand($"DELETE FROM details_commande WHERE id_commande IN (SELECT id_commande FROM commande WHERE id_membre = @id)", DatabaseConnection.Connexion))
                {
                    //Les paramètres de la requête sont ajoutés à l'aide de la méthode Parameters.AddWithValue pour éviter les problèmes de sécurité liés aux injections SQL.
                    command.Parameters.AddWithValue("@id", idMembre);
                    command.ExecuteNonQuery();
                }

                // Supprimer les commandes du membre
                using (MySqlCommand command = new MySqlCommand($"DELETE FROM commande WHERE id_membre = @id", DatabaseConnection.Connexion))
                {
                    //Les paramètres de la requête sont ajoutés à l'aide de la méthode Parameters.AddWithValue pour éviter les problèmes de sécurité liés aux injections SQL.
                    command.Parameters.AddWithValue("@id", idMembre);
                    command.ExecuteNonQuery();
                }

                // Supprimer le membre
                using (MySqlCommand command = new MySqlCommand($"DELETE FROM membre WHERE id_membre = @id", DatabaseConnection.Connexion))
                {
                    //Les paramètres de la requête sont ajoutés à l'aide de la méthode Parameters.AddWithValue pour éviter les problèmes de sécurité liés aux injections SQL.
                    command.Parameters.AddWithValue("@id", idMembre);
                    command.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex)
            {
                // Gérer l'exception spécifique de MySQL et afficher un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de la suppression du membre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Gérer toutes les autres exceptions génériques et afficher un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de la suppression du membre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Modification
        public static bool modifierprofil(int id, string pseudo, string mdp, string nom, string prenom, string email, string civilite, string ville, string codepostal, string adresse)
        {
            try
            {
                using (MySqlCommand command = new MySqlCommand($"update membre set pseudo = @pseudo, mdp = IF(@mdp IS NULL,mdp, SHA1(@mdp)), nom = @nom, prenom = @prenom, email = @email, " +
                                                    $"civilite = @civilite, ville = @ville, code_postal = @codepostal, adresse = @adresse " +
                                                    $"where id_membre = @id", DatabaseConnection.Connexion))
                {
                    // ajout des paramètres pour la requête sql
                    command.Parameters.AddWithValue("@pseudo", pseudo);
                    command.Parameters.AddWithValue("@mdp", string.IsNullOrWhiteSpace(mdp) ? null : mdp);
                    command.Parameters.AddWithValue("@nom", nom);
                    command.Parameters.AddWithValue("@prenom", prenom);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@civilite", civilite);
                    command.Parameters.AddWithValue("@ville", ville);
                    command.Parameters.AddWithValue("@codepostal", codepostal);
                    command.Parameters.AddWithValue("@adresse", adresse);
                    command.Parameters.AddWithValue("@id", id);

                    // Exécute la requête de mise à jour et retourne le nombre de lignes affectées dans la base de données
                    int rowsaffected = command.ExecuteNonQuery();

                    // Retourne true si au moins une ligne a été affectée, indiquant que la modification du profil a réussi, sinon retourne false
                    return rowsaffected > 0;

                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la modification du profil : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification du profil : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

        #region Ajout
        public static bool ajouterprofil(string pseudo, string mdp, string nom, string prenom, string email, string civilite, string ville, string codepostal, string adresse)
        {
            try
            {
                // Requête pour insérer un nouveau profil membre dans la table "membre"
                using (MySqlCommand command = new MySqlCommand($"INSERT INTO membre set pseudo = @pseudo, mdp = SHA1(@mdp), nom = @nom, prenom = @prenom, email = @email, " +
                                                    $"civilite = @civilite, ville = @ville, code_postal = @codepostal, adresse = @adresse ", DatabaseConnection.Connexion))
                {
                    // Ajout des paramètres pour la requête SQL
                    command.Parameters.AddWithValue("@pseudo", pseudo);
                    command.Parameters.AddWithValue("@mdp", mdp);
                    command.Parameters.AddWithValue("@nom", nom);
                    command.Parameters.AddWithValue("@prenom", prenom);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@civilite", civilite);
                    command.Parameters.AddWithValue("@ville", ville);
                    command.Parameters.AddWithValue("@codepostal", codepostal);
                    command.Parameters.AddWithValue("@adresse", adresse);

                    int rowsaffected = command.ExecuteNonQuery(); // Exécute la requête d'insertion et retourne le nombre de lignes affectées

                    return rowsaffected > 0; // Retourne true si au moins une ligne a été affectée, indiquant que l'ajout du profil a réussi, sinon retourne false
                }
            }
            catch (MySqlException ex)
            {
                // Gère l'exception spécifique de MySQL et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de l'ajout du profil : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                // Gère toutes les autres exceptions génériques et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors de l'ajout du profil : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

    }
}
