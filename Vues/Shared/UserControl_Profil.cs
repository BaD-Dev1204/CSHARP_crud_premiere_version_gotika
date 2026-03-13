using MonProjetGotika.Models;
using MonProjetGotika.Tools.Session;
using MySql.Data.MySqlClient;
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MonProjetGotika
{
    public partial class UserControl_Profil : UserControl
    {
        #region Champs privés

        // Indique si le formulaire est en mode édition
        private bool estEnModeEdition = false;

        // Fournit une fonctionnalité de gestion des erreurs pour les champs du formulaire
        private ErrorProvider errorProvider;

        #endregion

        #region Événements

        /// <summary>
        /// Événement déclenché lorsque le bouton "Modifier" est cliqué.
        /// </summary>
        public event EventHandler ModifierClick;

        #endregion

        #region Constructeur
        public UserControl_Profil()
        {
            // Initialiser les composants de l'interface utilisateur
            InitializeComponent();

            // Associer l'événement Click du bouton "btn_Modifier" à la méthode "btn_Modifier_Click"
            btn_Modifier.Click += btn_Modifier_Click;

            // Associer l'événement Click du bouton "btn_EnregistrerModification" à la méthode "btn_EnregistrerModification_Click"
            btn_EnregistrerModification.Click += btn_EnregistrerModification_Click;

            // Initialiser la variable "estEnModeEdition" à "false" pour indiquer que l'interface n'est pas en mode édition
            estEnModeEdition = false;

            // Initialisation de l'ErrorProvider, utilisé pour afficher des messages d'erreur associés à des contrôles d'interface utilisateur
            errorProvider = new ErrorProvider();
        }

        #endregion

        #region Gestion des evenements

        private void btn_Modifier_Click(object sender, EventArgs e)
        {
            if (!estEnModeEdition)
            {
                // Vérifie si l'interface n'est pas déjà en mode édition
                estEnModeEdition = true;

                // Change le texte du bouton "btn_Modifier" en "Annuler"
                btn_Modifier.Text = "Annuler";

                // Rend le bouton "btn_EnregistrerModification" visible
                btn_EnregistrerModification.Visible = true;

                // Appelle la méthode "SetChampsEditable" avec l'argument "true" pour rendre les champs éditables
                SetChampsEditable(true);

                // Déclenche l'événement "ModifierClick" en passant "this" (cette instance) et "EventArgs.Empty" comme arguments
                ModifierClick?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                // Si l'interface est déjà en mode édition
                estEnModeEdition = false;

                // Change le texte du bouton "btn_Modifier" en "Modifier"
                btn_Modifier.Text = "Modifier";

                // Rend le bouton "btn_EnregistrerModification" invisible
                btn_EnregistrerModification.Visible = false;

                // Appelle la méthode "SetChampsEditable" avec l'argument "false" pour rendre les champs non éditables
                SetChampsEditable(false);

                // Appelle la méthode "ChargerProfil" pour recharger les données du profil initial
                ChargerProfil();
            }
        }


        private void btn_EnregistrerModification_Click(object sender, EventArgs e)
        {
            #region Remplir les variables avec le contenue des textBox

            int idUser = Convert.ToInt32(textBoxId.Text);
            string pseudo = textBoxPseudo.Text;
            string mdp = textBoxMdp.Text;
            string nom = textBoxNom.Text;
            string prenom = textBoxPrenom.Text;
            string email = textBoxEmail.Text;
            string civilite = textBoxCivilite.Text;
            string ville = textBoxVille.Text;
            string codePostal = textBoxCodePostal.Text;
            string adresse = textBoxAdresse.Text;

            #endregion

            #region Effacer erreurs précédentes
            // Effacer les erreurs précédentes
            errorProvider.Clear();
            #endregion

            #region validation des champs

            // Valider les champs un par un

            if (!int.TryParse(textBoxId.Text, out int id))
            {
                // Vérifie si la conversion de la valeur de textBoxId en entier est réussie.
                // Si la conversion échoue, affiche un message d'erreur associé à textBoxId à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxId, "ID du membre non disponible ou invalide.");
                return;
            }

            if (!IsValidUsername(textBoxPseudo.Text))
            {
                // Vérifie si la valeur de textBoxPseudo correspond à un pseudo valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxPseudo à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxPseudo, "Le pseudo est invalide. Utilisez des lettres, des chiffres et les caractères spéciaux suivants : _ - .");
                return;
            }

            // Vérifier si le mot de passe est vide ou invalide lors de l'ajout d'un nouveau membre
            if (idUser <= 0 && string.IsNullOrEmpty(mdp))
            {
                // Vérifie si l'ID de l'utilisateur est inférieur ou égal à 0 et si le mot de passe est vide ou nul.
                // Si les conditions sont satisfaites, affiche un message d'erreur associé à textBoxMdp à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxMdp, "Le mot de passe est obligatoire lors de l'ajout d'un nouveau membre.");
                return;
            }
            else if (!string.IsNullOrEmpty(mdp) && !IsValidPassword(mdp))
            {
                // Vérifie si le mot de passe n'est pas vide ou nul et s'il correspond à un mot de passe valide.
                // Si le mot de passe est invalide, affiche un message d'erreur associé à textBoxMdp à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxMdp, "Le mot de passe est invalide. Il doit contenir au moins une lettre minuscule, une lettre majuscule, un chiffre et un caractère spécial. La longueur minimale est de 8 caractères.");
                return;
            }

            if (!IsValidName(textBoxNom.Text))
            {
                // Vérifie si la valeur de textBoxNom correspond à un nom valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxNom à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxNom, "Le nom est invalide. Utilisez uniquement des lettres.");
                return;
            }

            if (!IsValidName(textBoxPrenom.Text))
            {
                // Vérifie si la valeur de textBoxPrenom correspond à un prénom valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxPrenom à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxPrenom, "Le prénom est invalide. Utilisez uniquement des lettres.");
                return;
            }

            if (!IsValidEmail(textBoxEmail.Text))
            {
                // Vérifie si la valeur de textBoxEmail correspond à une adresse email valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxEmail à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxEmail, "L'adresse email est invalide.");
                return;
            }

            if (!IsValidCivilite(textBoxCivilite.Text))
            {
                // Vérifie si la valeur de textBoxCivilite correspond à une civilité valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxCivilite à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxCivilite, "La civilité est invalide. Utilisez uniquement M ou F.");
                return;
            }

            if (!IsValidAddress(textBoxVille.Text))
            {
                // Vérifie si la valeur de textBoxVille correspond à une ville valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxVille à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxVille, "La ville est invalide. Utilisez uniquement des lettres, des chiffres, des tirets, des tirets bas, des virgules, des points et des espaces. La longueur minimale est de 5 caractères et la longueur maximale est de 40 caractères.");
                return;
            }

            if (!IsValidPostalCode(textBoxCodePostal.Text))
            {
                // Vérifie si la valeur de textBoxCodePostal correspond à un code postal valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxCodePostal à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxCodePostal, "Le code postal est invalide. Utilisez uniquement des chiffres. La longueur doit être exactement de 4 chiffres.");
                return;
            }

            if (!IsValidAddress(textBoxAdresse.Text))
            {
                // Vérifie si la valeur de textBoxAdresse correspond à une adresse valide.
                // Si la valeur est invalide, affiche un message d'erreur associé à textBoxAdresse à l'aide de l'ErrorProvider.
                errorProvider.SetError(textBoxAdresse, "L'adresse est invalide. Utilisez uniquement des lettres, des chiffres, des tirets, des tirets bas, des virgules, des points et des espaces. La longueur minimale est de 5 caractères et la longueur maximale est de 40 caractères.");
                return;
            }

            #endregion

            #region Enregistrement
            // Tous les champs sont valides, continuer avec l'enregistrement
            if (idUser <= 0)
            {
                // Vérifie si l'ID de l'utilisateur est inférieur ou égal à 0, ce qui indique l'ajout d'un nouveau membre.

                if (CRUD_Membre.ajouterprofil(pseudo, mdp, nom, prenom, email, civilite, ville, codePostal, adresse))
                {
                    // Appelle la méthode "ajouterprofil" du CRUD_Membre pour ajouter un nouveau profil avec les informations spécifiées.
                    // Si l'ajout réussit, affiche un message de succès à l'aide de la MessageBox.
                    MessageBox.Show("Ajout enregistré avec succès !");

                    // Rend le bouton "btn_EnregistrerModification" invisible.
                    btn_EnregistrerModification.Visible = false;

                    // Modifie le texte du bouton "btn_Modifier" pour afficher "Modifier".
                    btn_Modifier.Text = "Modifier";

                    // Rend les champs non éditables en appelant la méthode "SetChampsEditable" avec l'argument "false".
                    SetChampsEditable(false);
                }
                else
                {
                    // Si l'ajout échoue, affiche un message d'erreur à l'aide de la MessageBox.
                    MessageBox.Show("Erreur lors de l'enregistrement de l'ajout.");
                }
            }
            else
            {
                // Si l'ID de l'utilisateur est supérieur à 0, cela indique une modification d'un profil existant.

                if (CRUD_Membre.modifierprofil(idUser, pseudo, mdp, nom, prenom, email, civilite, ville, codePostal, adresse))
                {
                    // Appelle la méthode "modifierprofil" du CRUD_Membre pour mettre à jour le profil existant avec les nouvelles informations spécifiées.
                    // Si la modification réussit, affiche un message de succès à l'aide de la MessageBox.
                    MessageBox.Show("Modifications enregistrées avec succès !");

                    // Rend le bouton "btn_EnregistrerModification" invisible.
                    btn_EnregistrerModification.Visible = false;

                    // Modifie le texte du bouton "btn_Modifier" pour afficher "Modifier".
                    btn_Modifier.Text = "Modifier";

                    // Rend les champs non éditables en appelant la méthode "SetChampsEditable" avec l'argument "false".
                    SetChampsEditable(false);
                }
                else
                {
                    // Si la modification échoue, affiche un message d'erreur à l'aide de la MessageBox.
                    MessageBox.Show("Erreur lors de l'enregistrement des modifications.");
                }
            }

            #endregion

        }
        #endregion

        public void SetChampsEditable(bool editable)
        {
            // Définit l'attribut "ReadOnly" de chaque champ de texte en fonction de la valeur du paramètre "editable".

            // Le champ textBoxId est en lecture seule (ReadOnly = true).
            textBoxId.ReadOnly = true;

            // Les autres champs sont en lecture seule si "editable" est faux, sinon ils sont éditables.
            textBoxPseudo.ReadOnly = !editable;
            textBoxMdp.ReadOnly = !editable;
            textBoxNom.ReadOnly = !editable;
            textBoxPrenom.ReadOnly = !editable;
            textBoxEmail.ReadOnly = !editable;
            textBoxCivilite.ReadOnly = !editable;
            textBoxVille.ReadOnly = !editable;
            textBoxCodePostal.ReadOnly = !editable;
            textBoxAdresse.ReadOnly = !editable;

            // Le champ textBoxStatut est en lecture seule (ReadOnly = true).
            textBoxStatut.ReadOnly = true;
        }

        public void ChargerProfil(int id = 0)
        {
            // Charge les informations du profil à afficher dans les champs de texte.
            // Si aucun ID n'est spécifié, utilise l'ID de la session en cours.

            if (id <= 0)
            {
                // Si l'ID est inférieur ou égal à zéro, utilise l'ID de la session en cours.
                id = Session.Id;
            }

            // Charge les informations du profil à partir de la base de données en utilisant l'ID spécifié.
            Membre membre = CRUD_Membre.ChargerProfil(id);

            // Affecte les valeurs du profil aux champs de texte correspondants.
            textBoxId.Text = id.ToString();
            textBoxPseudo.Text = membre.Pseudo;
            textBoxMdp.Text = "";
            textBoxNom.Text = membre.Nom;
            textBoxPrenom.Text = membre.Prenom;
            textBoxEmail.Text = membre.Email;
            textBoxCivilite.Text = membre.Civilite;
            textBoxVille.Text = membre.Ville;
            textBoxCodePostal.Text = membre.CodePostal;
            textBoxAdresse.Text = membre.Adresse;
            textBoxStatut.Text = membre.Statut.ToString();
        }

        public void ReinitialiserProfil()
        {
            // Réinitialise les champs de texte du profil en les vidant.

            textBoxId.Text = "0";
            textBoxPseudo.Text = "";
            textBoxMdp.Text = "";
            textBoxNom.Text = "";
            textBoxPrenom.Text = "";
            textBoxEmail.Text = "";
            textBoxCivilite.Text = "";
            textBoxVille.Text = "";
            textBoxCodePostal.Text = "";
            textBoxAdresse.Text = "";
            textBoxStatut.Text = "";
        }

        public void RendreAjoutPossible()
        {
            // Modifie le texte du bouton "btn_Modifier" pour afficher "Ajouter".
            btn_Modifier.Text = "Ajouter";
        }


        #region Validation des champs 
        // Méthodes de validation des champs
        private bool IsValidEmail(string email)
        {
            // Utilise une expression régulière pour valider le format de l'adresse email

            // Modèle de l'expression régulière pour l'adresse email
            string pattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

            // Vérifie si l'adresse email correspond au modèle
            return Regex.IsMatch(email, pattern);
        }

        private bool IsValidPostalCode(string codePostal)
        {
            // Vérifie si le code postal contient exactement 4 chiffres
            return codePostal.Length == 4 && int.TryParse(codePostal, out _);
        }

        private bool IsValidName(string name)
        {
            // Vérifie si le nom ne contient que des lettres de l'alphabet (minuscules et majuscules)

            // Modèle de l'expression régulière pour le nom
            string pattern = @"^[a-zA-Z]+$";

            // Vérifie si le nom correspond au modèle
            return Regex.IsMatch(name, pattern);
        }

        private bool IsValidUsername(string username)
        {
            // Vérifie si le pseudo respecte les contraintes

            // Modèle de l'expression régulière pour le pseudo
            string pattern = @"^[a-zA-Z0-9_.-]{1,20}$";

            // Vérifie si le pseudo correspond au modèle
            return Regex.IsMatch(username, pattern);
        }

        private bool IsValidPassword(string password)
        {
            // Vérifie si le mot de passe contient au moins une lettre minuscule, une lettre majuscule, un chiffre et un caractère spécial

            // Modèle de l'expression régulière pour le mot de passe
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&.])[A-Za-z\d@$!%*?&.]{8,}$";

            // Vérifie si le mot de passe correspond au modèle
            return Regex.IsMatch(password, pattern);
        }

        private bool IsValidAddress(string address)
        {
            // Vérifie si l'adresse contient entre 5 et 40 caractères et ne contient que des lettres de l'alphabet (minuscules et majuscules), des chiffres, des tirets, des tirets bas, des virgules, des points et des espaces

            // Modèle de l'expression régulière pour l'adresse
            string pattern = @"^[a-zA-Z0-9\s\-\,\._\p{L}]{5,40}$";

            // Vérifie si l'adresse correspond au modèle
            return Regex.IsMatch(address, pattern);
        }

        private bool IsValidCivilite(string civilite)
        {
            // Valide la civilité selon les contraintes
            // Vous pouvez utiliser vos propres règles de validation ici

            // Vérifie si la civilité est "m" ou "f"
            return civilite == "m" || civilite == "f";
        }

        #endregion
    }
}
