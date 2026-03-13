using MonProjetGotika.Connection;
using MonProjetGotika.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace MonProjetGotika.CRUD
{
    public static class CRUD_Commande
    {
        #region Charger commandes 
        public static DataTable ChargerCommandeMembre(int idMembre)
        {
            // Crée un nouvel objet DataTable pour stocker les résultats de la requête
            DataTable table = new DataTable();

            try
            {
                // Requête pour charger les commandes d'un membre spécifique avec les détails de commande et les informations produit associées
                using (MySqlCommand command = new MySqlCommand(
                    @"SELECT commande.id_commande, commande.montant, commande.date_enregistrement, commande.etat,
                    details_commande.id_details_commande, details_commande.id_produit, details_commande.quantite, details_commande.prix,
                    produit.reference, produit.categorie, produit.titre, produit.taille, produit.prix
                    FROM commande
                    INNER JOIN details_commande ON commande.id_commande = details_commande.id_commande
                    INNER JOIN produit ON details_commande.id_produit = produit.id_produit
                    WHERE commande.id_membre = @id", DatabaseConnection.Connexion))
                {
                    // Ajoute un paramètre à la commande SQL pour spécifier l'ID du membre
                    command.Parameters.AddWithValue("@id", idMembre);

                    // Utilise un adaptateur MySqlDataAdapter pour exécuter la commande
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        // Remplit la DataTable avec les résultats de la requête
                        adapter.Fill(table);
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Gère l'exception spécifique de MySQL et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors du chargement des commandes du membre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Gère toutes les autres exceptions génériques et affiche un message d'erreur approprié dans une MessageBox
                MessageBox.Show("Erreur lors du chargement des commandes du membre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return table; // Retourne la DataTable contenant les commandes du membre
        }
        #endregion
    }
}
