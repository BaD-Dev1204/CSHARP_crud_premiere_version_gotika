using MonProjetGotika.CRUD;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace MonProjetGotika
{
    public partial class UserControl_GestionMembres : UserControl
    {
        #region Champs privés

        // ContextMenuStrip utilisé pour le menu contextuel du dataGridViewMembres
        private ContextMenuStrip contextMenuStrip;

        // Variable pour le mode d'édition
        private bool modeEdition = false;

        // Instance de la page de traitement
        private Form_Traitement_Control pageTraitement;

        // Instance du UserControl_Profil
        private UserControl_Profil profil = new UserControl_Profil();

        // Nom de la colonne "id_membre" dans le dataGridViewMembres
        private const string ColonneIdMembre = "id_membre";

        #endregion

        #region Constructeur

        // Classe UserControl_GestionMembres, représentant un contrôle utilisateur pour la gestion des membres.
        public UserControl_GestionMembres(Form_Traitement_Control form)
        {
            // Initialise les composants du contrôle utilisateur.
            InitializeComponent();

            // Affecte l'instance de la page de traitement passée en paramètre à la variable pageTraitement.
            pageTraitement = form;
        }


        #endregion

        #region Méthodes publiques

        /// <summary>
        /// Affiche les membres dans le contrôle utilisateur.
        /// </summary>
        public void AfficherMembres()
        {
            try
            {
                // Récupère les membres depuis la base de données sous forme d'un DataTable.
                DataTable table = CRUD_Membre.RecupererMembres();

                // Obtient le nombre de membres dans la table.
                int nombreMembres = table.Rows.Count;

                // Affiche le nombre de membres dans le label lbl_NombreMembres.
                lbl_NombreMembres.Text = "Nombre de membre(s) : " + nombreMembres;

                // Lie le DataTable à la source de données du dataGridViewMembres pour afficher les membres.
                dataGridViewMembres.DataSource = table;

                // Appelle la méthode pour ajuster la taille des colonnes du dataGridViewMembres.
                AjusterTailleColonnes();
            }
            catch (MySqlException ex)
            {
                // Affiche un message d'erreur spécifique en cas d'erreur de communication avec la base de données.
                MessageBox.Show("Une erreur s'est produite lors de la communication avec la base de données : " + ex.Message, "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur générique en cas d'erreur lors de la récupération des membres.
                MessageBox.Show("Une erreur s'est produite lors de la récupération des membres : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #endregion

        #region Événements

        /// <summary>
        /// Événement de chargement du formulaire GestionMembres.
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement.</param>
        /// <param name="e">Les arguments de l'événement.</param>
        private void GestionMembres_Load(object sender, EventArgs e)
        {
            try
            {
                // Appelle la méthode pour afficher le dataGridViewMembres avec les fonctionnalités nécessaires.
                AfficherDataGridViewFonctionnel();
            }
            catch (MySqlException ex)
            {
                // Affiche un message d'erreur spécifique en cas d'erreur de communication avec la base de données.
                MessageBox.Show("Une erreur s'est produite lors de la communication avec la base de données : " + ex.Message, "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur générique en cas d'erreur lors du chargement des membres.
                MessageBox.Show("Une erreur s'est produite lors du chargement des membres : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Événement du clic sur le bouton "Ajouter Membre".
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement.</param>
        /// <param name="e">Les arguments de l'événement.</param>
        private void btn_AjouterMembre_Click(object sender, EventArgs e)
        {
            try
            {
                // Appelle la méthode pour afficher un profil vierge dans la page de traitement.
                pageTraitement.AfficherProfilVierge();

                // Active la possibilité d'ajouter un membre dans le profil.
                profil.RendreAjoutPossible();

                // Définit le style d'ancrage du UserControl_Profil pour remplir l'espace disponible.
                profil.Dock = DockStyle.Fill;
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur en cas d'échec lors de l'ajout d'un nouveau membre.
                MessageBox.Show("Une erreur s'est produite lors de l'ajout d'un nouveau membre : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #endregion

        #region Méthodes privées

            #region Suppression de membre sélectionné dans le dataGridViewMembres

        /// <summary>
        /// Événement du clic sur le menu contextuel "Supprimer".
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement.</param>
        /// <param name="e">Les arguments de l'événement.</param>
        private void supprimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Vérifie si une ligne est sélectionnée dans le dataGridViewMembres
                if (dataGridViewMembres.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner un membre à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Récupère l'id du membre sélectionné à partir de la première cellule de la ligne sélectionnée
                int idMembre = Convert.ToInt32(dataGridViewMembres.SelectedRows[0].Cells[ColonneIdMembre].Value);

                // Demande une confirmation de suppression à l'utilisateur
                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet utilisateur ?", "Confirmation de suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                // Vérifie si l'utilisateur a confirmé la suppression
                if (result == DialogResult.Yes)
                {
                    // Supprime le membre de la base de données en utilisant l'id récupéré
                    CRUD_Membre.SupprimerMembre(idMembre);

                    // Réaffiche les membres dans le dataGridViewMembres
                    AfficherMembres();

                    // Affiche un message de succès pour informer que l'utilisateur a été supprimé avec succès
                    MessageBox.Show("L'utilisateur a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (MySqlException ex)
            {
                // Affiche un message d'erreur spécifique en cas d'erreur MySQL lors de la suppression de l'utilisateur
                MessageBox.Show("Une erreur s'est produite lors de la suppression de l'utilisateur : " + ex.Message, "Erreur MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur générique en cas d'erreur lors de la suppression de l'utilisateur
                MessageBox.Show("Une erreur s'est produite lors de la suppression de l'utilisateur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #endregion

            #region Ajout du menu contextuel pour le dataGridViewMembres

        /// <summary>
        /// Ajoute le menu contextuel pour le dataGridViewMembres.
        /// </summary>
        private void AjouterMenuContextuel()
        {
            try
            {
                // Crée une nouvelle instance de ContextMenuStrip
                contextMenuStrip = new ContextMenuStrip();

                // Crée les éléments du menu contextuel : "Supprimer", "Modifier", "Consulter les commandes"
                ToolStripMenuItem supprimerToolStripMenuItem = new ToolStripMenuItem("Supprimer");
                ToolStripMenuItem modifierProfilToolStripMenuItem = new ToolStripMenuItem("Modifier");
                ToolStripMenuItem consulterCommandesToolStripMenuItem = new ToolStripMenuItem("Consulter les commandes");

                // Associe les événements de clic aux éléments du menu contextuel
                supprimerToolStripMenuItem.Click += supprimerToolStripMenuItem_Click;
                modifierProfilToolStripMenuItem.Click += modifierProfilToolStripMenuItem_Click;
                consulterCommandesToolStripMenuItem.Click += consulterCommandesToolStripMenuItem_Click;

                // Ajoute les éléments du menu contextuel au ContextMenuStrip
                contextMenuStrip.Items.AddRange(new ToolStripItem[] { supprimerToolStripMenuItem, modifierProfilToolStripMenuItem, consulterCommandesToolStripMenuItem });

                // Associe le ContextMenuStrip au dataGridViewMembres
                dataGridViewMembres.ContextMenuStrip = contextMenuStrip;
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur en cas d'erreur lors de l'ajout du menu contextuel
                MessageBox.Show("Une erreur s'est produite lors de l'ajout du menu contextuel : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #endregion

            #region Modification du profil d'un membre

        /// <summary>
        /// Gère le clic sur le menu contextuel "Modifier".
        /// </summary>
        private void modifierProfilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewMembres.SelectedRows.Count == 0)
                {
                    // Affiche un message d'erreur si aucun membre n'est sélectionné pour la modification du profil
                    MessageBox.Show("Veuillez sélectionner un membre pour modifier son profil.");
                    return;
                }

                // Récupère l'id du membre sélectionné
                int idMembre = Convert.ToInt32(dataGridViewMembres.SelectedRows[0].Cells[ColonneIdMembre].Value);

                // Affiche le profil du membre dans la page de traitement en tant qu'administrateur
                pageTraitement.AfficherProfilAdmin(idMembre);
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur en cas d'erreur lors de la modification du profil du membre
                MessageBox.Show("Une erreur s'est produite lors de la modification du profil du membre : " + ex.Message);
            }
        }


        #endregion

            #region Consultation des commandes d'un membre

        /// <summary>
        /// Gère le clic sur le menu contextuel "Consulter les commandes".
        /// </summary>
        private void consulterCommandesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewMembres.SelectedRows.Count == 0)
                {
                    // Affiche un message d'erreur si aucun membre n'est sélectionné pour la consultation des commandes
                    MessageBox.Show("Veuillez sélectionner un membre pour consulter ses commandes.");
                    return;
                }

                // Récupère l'id du membre sélectionné
                int idMembre = Convert.ToInt32(dataGridViewMembres.SelectedRows[0].Cells[ColonneIdMembre].Value);

                // Appelle la méthode pour consulter les commandes du membre dans la page de traitement
                pageTraitement.ConsulterCommandesMembre(idMembre);
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur en cas d'erreur lors de la consultation des commandes du membre
                MessageBox.Show("Une erreur s'est produite lors de la consultation des commandes du membre : " + ex.Message);
            }
        }


        #endregion

            #region Gestion de l'édition des cellules du dataGridViewMembres

        /// <summary>
        /// Gère le début de l'édition d'une cellule dans le dataGridViewMembres.
        /// </summary>
        private void dataGridViewMembres_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            try
            {
                if (!modeEdition)
                {
                    // Annule l'édition de la cellule si le mode d'édition n'est pas activé
                    e.Cancel = true;
                }
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur en cas d'erreur lors de l'édition de la cellule
                MessageBox.Show("Une erreur s'est produite lors de l'édition de la cellule : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        #endregion

            #region Ajustement de la taille des colonnes du dataGridViewMembres

        /// <summary>
        /// Ajuste la taille des colonnes du dataGridViewMembres.
        /// </summary>
        private void AjusterTailleColonnes()
        {
            try
            {
                // Désactive le mode de dimension automatique des colonnes
                dataGridViewMembres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                // Parcourt chaque colonne du dataGridViewMembres
                foreach (DataGridViewColumn column in dataGridViewMembres.Columns)
                {
                    // Ajuste le mode de dimension automatique de la colonne pour remplir l'espace disponible
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    // Active le retour à la ligne automatique pour le contenu de la colonne
                    column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur en cas d'erreur lors de l'ajustement des tailles des colonnes
                MessageBox.Show("Une erreur s'est produite lors de l'ajustement des tailles des colonnes : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

            #region Affichage fonctionnel du dataGridViewMembres

        /// <summary>
        /// Affiche le dataGridViewMembres de manière fonctionnelle.
        /// </summary>
        private void AfficherDataGridViewFonctionnel()
        {
            try
            {
                // Affiche les membres dans le dataGridViewMembres
                AfficherMembres();

                // Ajoute le menu contextuel pour le dataGridViewMembres
                AjouterMenuContextuel();

                // Désactive l'édition des cellules du dataGridViewMembres
                dataGridViewMembres.ReadOnly = true;

                // Ajoute le gestionnaire d'événement dataGridViewMembres_CellBeginEdit
                dataGridViewMembres.CellBeginEdit += dataGridViewMembres_CellBeginEdit;

                // Appelle la méthode pour ajuster la taille des colonnes du dataGridViewMembres
                AjusterTailleColonnes();
            }
            catch (Exception ex)
            {
                // Affiche un message d'erreur en cas d'erreur lors de l'affichage du DataGridView
                MessageBox.Show("Une erreur s'est produite lors de l'affichage du DataGridView : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #endregion

    }
}
