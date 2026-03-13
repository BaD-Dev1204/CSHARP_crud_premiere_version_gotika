using MonProjetGotika.CRUD; // Importer la classe CRUD_Commande
using MySql.Data.MySqlClient; // Importer la bibliothèque MySQL
using System; // Importer le namespace System
using System.Data; // Importer le namespace System.Data
using System.Windows.Forms; // Importer le namespace System.Windows.Forms

namespace MonProjetGotika
{
    public partial class UserControl_GestionCommande : UserControl
    {
        #region Constructeur

        /// <summary>
        /// Constructeur de la classe UserControl_GestionCommande.
        /// </summary>
        public UserControl_GestionCommande()
        {
            InitializeComponent(); // Initialiser les composants du UserControl
        }

        #endregion

        #region Affichage des commandes d'un membre

        // <summary>
        /// Affiche les commandes d'un membre.
        /// </summary>
        /// <param name="id">L'identifiant du membre.</param>
        /// <returns>Retourne true si les commandes ont été affichées avec succès, sinon false.</returns>
        public bool AfficherCommandesMembre(int id)
        {
            try
            {
                // Appeler la méthode ChargerCommandeMembre de la classe CRUD_Commande pour récupérer les commandes du membre
                DataTable table = CRUD_Commande.ChargerCommandeMembre(id);

                // Obtenir le nombre de commandes dans la table
                int nombreCommandes = table.Rows.Count;

                // Vérifier si le membre a des commandes
                if (nombreCommandes > 0)
                {
                    // Afficher le nombre de commandes dans le label lbl_NombreCommandes
                    lbl_NombreCommandes.Text = "Nombre de commande(s) : " + nombreCommandes;

                    // Définir la source de données du dataGridViewCommande comme la table des commandes
                    dataGridViewCommande.DataSource = table;

                    // Appeler la méthode AjusterTailleColonnes pour ajuster la taille des colonnes du dataGridViewCommande
                    AjusterTailleColonnes();

                    // Retourner true pour indiquer que l'affichage des commandes du membre a réussi
                    return true;
                }
                else
                {
                    // Cacher le label lbl_NombreCommandes
                    lbl_NombreCommandes.Visible = false;

                    // Cacher le dataGridViewCommande
                    dataGridViewCommande.Visible = false;

                    // Afficher un message indiquant qu'aucune commande n'est enregistrée pour ce membre
                    MessageBox.Show("Ce membre n'a aucune commande enregistrée.", "Aucune commande", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Retourner false pour indiquer qu'il n'y a pas de commandes à afficher
                    return false;
                }
            }
            catch (MySqlException ex)
            {
                // Afficher un message d'erreur indiquant qu'une erreur s'est produite lors de la communication avec la base de données
                MessageBox.Show("Une erreur s'est produite lors de la communication avec la base de données : " + ex.Message, "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Retourner false pour indiquer qu'il y a eu une erreur lors de la communication avec la base de données
                return false;
            }
            catch (Exception ex)
            {
                // Afficher un message d'erreur indiquant qu'une erreur s'est produite lors de l'affichage des commandes du membre
                MessageBox.Show("Une erreur s'est produite lors de l'affichage des commandes du membre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Retourner false pour indiquer qu'il y a eu une erreur lors de l'affichage des commandes du membre
                return false;
            }
        }


        #endregion

        #region Ajustement de la taille des colonnes

        /// <summary>
        /// Ajuste la taille des colonnes du dataGridViewCommande pour remplir complètement le contrôle.
        /// </summary>
        private void AjusterTailleColonnes()
        {
            // Définir la mode de redimensionnement des colonnes du dataGridViewCommande sur "Fill"
            dataGridViewCommande.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Activer le mode de retour à la ligne automatique pour le contenu des cellules du dataGridViewCommande
            dataGridViewCommande.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }


        #endregion
    }
}
