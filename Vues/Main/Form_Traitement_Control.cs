using System;
using System.Windows.Forms;

namespace MonProjetGotika
{
    public partial class Form_Traitement_Control : Form
    {
        #region Références

        // Référence à l'instance de la classe UserControl_Profil utilisée pour afficher le profil utilisateur
        private UserControl_Profil profil;
        // Référence à l'instance de la classe UserControl_GestionMembres utilisée pour gérer les membres
        private UserControl_GestionMembres gestionMembres;
        // Référence à l'instance de la classe UserControl_GestionCommande utilisée pour gérer les commandes
        private UserControl_GestionCommande commandes;

        #endregion

        #region Constructeur

        public Form_Traitement_Control()
        {
            InitializeComponent();
            profil = new UserControl_Profil();
            gestionMembres = new UserControl_GestionMembres(this);
            PageTraitement_Load(this, EventArgs.Empty);
        }

        #endregion

        #region Événements

        private void PageTraitement_Load(object sender, EventArgs e)
        {
            // Efface le contenu du panneau
            panel1.Controls.Clear();
        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            // Affiche le profil administrateur
            AfficherProfilAdmin();
        }

        private void btnGestionMembres_Click(object sender, EventArgs e)
        {
            try
            {
                // Efface le contenu du panneau
                panel1.Controls.Clear();

                // Ajuste le dock du contrôle UserControl_GestionMembres pour remplir le panneau
                gestionMembres.Dock = DockStyle.Fill;

                // Affiche la liste des membres
                gestionMembres.AfficherMembres();

                // Ajoute le contrôle UserControl_GestionMembres au panneau
                panel1.Controls.Add(gestionMembres);
            }
            catch (Exception ex)
            {
                // Gérer l'exception et afficher un message d'erreur
                MessageBox.Show($"Une erreur s'est produite lors de l'affichage de la gestion des membres : {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Méthodes publiques

        public void AjouterProfilControl(UserControl_Profil profil)
        {
            // Affiche un profil vierge
            AfficherProfilVierge();
        }

        public void AfficherProfilAdmin(int id = 0)
        {
            try
            {
                // Efface le contenu du panneau
                panel1.Controls.Clear();

                // Affiche un profil vierge
                AfficherProfilVierge();

                // Charge le profil administrateur avec l'ID spécifié
                profil.ChargerProfil(id);
            }
            catch (Exception ex)
            {
                // Gérer l'exception et afficher un message d'erreur
                MessageBox.Show($"Une erreur s'est produite lors de l'affichage du profil administrateur : {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ConsulterCommandesMembre(int id)
        {
            try
            {
                // Crée une instance de UserControl_GestionCommande
                commandes = new UserControl_GestionCommande();

                // Efface le contenu du panneau
                panel1.Controls.Clear();

                // Ajoute le contrôle UserControl_GestionCommande au panneau
                panel1.Controls.Add(commandes);

                // Affiche les commandes du membre avec l'ID spécifié
                commandes.AfficherCommandesMembre(id);

                // Ajuste le dock du contrôle UserControl_GestionCommande pour remplir le panneau
                commandes.Dock = DockStyle.Fill;
            }
            catch (Exception ex)
            {
                // Gérer l'exception et afficher un message d'erreur
                MessageBox.Show($"Une erreur s'est produite lors de la consultation des commandes du membre : {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void AfficherProfilVierge()
        {
            try
            {
                // Réinitialise le profil
                profil.ReinitialiserProfil();

                // Efface le contenu du panneau
                panel1.Controls.Clear();

                // Ajuste le dock du contrôle UserControl_Profil pour remplir le panneau
                profil.Dock = DockStyle.Fill;

                // Ajoute le contrôle UserControl_Profil au panneau
                panel1.Controls.Add(profil);

                // Rend le profil visible
                profil.Visible = true;
            }
            catch (Exception ex)
            {
                // Gérer l'exception et afficher un message d'erreur
                MessageBox.Show($"Une erreur s'est produite lors de l'affichage du profil vierge : {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
