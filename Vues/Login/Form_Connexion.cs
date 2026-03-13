using MonProjetGotika.Models;
using MonProjetGotika.Tools.Session;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace MonProjetGotika
{
    // Classe partielle représentant le formulaire de connexion
    public partial class Form_Connexion : Form
    {
        #region Références

        // Référence à la page de traitement
        private Form_Traitement_Control pageTraitement;
        // ErrorProvider pour afficher les erreurs
        private ErrorProvider errorProvider;

        #endregion

        #region Constructeur

        public Form_Connexion()
        {
            InitializeComponent();
            pageTraitement = new Form_Traitement_Control();
            errorProvider = new ErrorProvider();
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        #endregion

        #region Événements

        private void btn_Connexion_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();

            try
            {
                string pseudo = textBoxPseudo.Text.Trim();
                string mdp = textBoxMdp.Text.Trim();

                if (string.IsNullOrWhiteSpace(pseudo))
                {
                    errorProvider.SetError(textBoxPseudo, "Veuillez saisir le pseudo.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(mdp))
                {
                    errorProvider.SetError(textBoxMdp, "Veuillez saisir le mot de passe.");
                    return;
                }

                Membre connexionAdmin = new Membre(pseudo, mdp);

                CRUD_Membre.Login(pseudo, mdp);

                if (Session.IsAdmin())
                {
                    Membre utilisateur = CRUD_Membre.ChargerProfil(Session.Id);
                    pageTraitement.AfficherProfilAdmin();
                    pageTraitement.Show();
                }
                else
                {
                    MessageBox.Show("Vous devez être un administrateur pour vous connecter.");
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur lors de la connexion à la base de données : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur s'est produite : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
