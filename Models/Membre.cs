namespace MonProjetGotika.Models // Déclaration du namespace MonProjetGotika.Models
{
    public class Membre // Déclaration de la classe Membre
    {
        #region Attributs

        private string _Pseudo; // Déclaration de l'attribut privé _Pseudo qui stocke le pseudo de l'administrateur
        private string _Mdp; // Déclaration de l'attribut privé _Mdp qui stocke le mot de passe de l'administrateur
        private int _Id; // Déclaration de l'attribut privé _Id qui stocke l'identifiant du membre
        private string _Nom; // Déclaration de l'attribut privé _Nom qui stocke le nom du membre
        private string _Prenom; // Déclaration de l'attribut privé _Prenom qui stocke le prénom du membre
        private string _Email; // Déclaration de l'attribut privé _Email qui stocke l'email du membre
        private string _Civilite; // Déclaration de l'attribut privé _Civilite qui stocke la civilité du membre
        private string _Ville; // Déclaration de l'attribut privé _Ville qui stocke la ville du membre
        private string _CodePostal; // Déclaration de l'attribut privé _CodePostal qui stocke le code postal du membre
        private string _Adresse; // Déclaration de l'attribut privé _Adresse qui stocke l'adresse du membre
        private int _Statut; // Déclaration de l'attribut privé _Statut qui stocke le statut du membre

        #endregion

        #region Propriétés

        public string Pseudo
        {
            get { return _Pseudo; } // Accesseur pour la propriété Pseudo qui retourne la valeur de l'attribut _Pseudo
            private set { _Pseudo = value; } // Mutateur privé pour la propriété Pseudo qui attribue une valeur à l'attribut _Pseudo
        }

        public string Mdp
        {
            get { return _Mdp; } // Accesseur pour la propriété Mdp qui retourne la valeur de l'attribut _Mdp
            private set { _Mdp = value; } // Mutateur privé pour la propriété Mdp qui attribue une valeur à l'attribut _Mdp
        }

        public int Id
        {
            get { return _Id; } // Accesseur pour la propriété Id qui retourne la valeur de l'attribut _Id
            private set { _Id = value; } // Mutateur privé pour la propriété Id qui attribue une valeur à l'attribut _Id
        }

        public string Nom
        {
            get { return _Nom; } // Accesseur pour la propriété Nom qui retourne la valeur de l'attribut _Nom
            private set { _Nom = value; } // Mutateur privé pour la propriété Nom qui attribue une valeur à l'attribut _Nom
        }

        public string Prenom
        {
            get { return _Prenom; } // Accesseur pour la propriété Prenom qui retourne la valeur de l'attribut _Prenom
            private set { _Prenom = value; } // Mutateur privé pour la propriété Prenom qui attribue une valeur à l'attribut _Prenom
        }

        public string Email
        {
            get { return _Email; } // Accesseur pour la propriété Email qui retourne la valeur de l'attribut _Email
            private set { _Email = value; } // Mutateur privé pour la propriété Email qui attribue une valeur à l'attribut _Email
        }

        public string Civilite
        {
            get { return _Civilite; } // Accesseur pour la propriété Civilite qui retourne la valeur de l'attribut _Civilite
            private set { _Civilite = value; } // Mutateur privé pour la propriété Civilite qui attribue une valeur à l'attribut _Civilite
        }

        public string Ville
        {
            get { return _Ville; } // Accesseur pour la propriété Ville qui retourne la valeur de l'attribut _Ville
            private set { _Ville = value; } // Mutateur privé pour la propriété Ville qui attribue une valeur à l'attribut _Ville
        }

        public string CodePostal
        {
            get { return _CodePostal; } // Accesseur pour la propriété CodePostal qui retourne la valeur de l'attribut _CodePostal
            private set { _CodePostal = value; } // Mutateur privé pour la propriété CodePostal qui attribue une valeur à l'attribut _CodePostal
        }

        public string Adresse
        {
            get { return _Adresse; } // Accesseur pour la propriété Adresse qui retourne la valeur de l'attribut _Adresse
            private set { _Adresse = value; } // Mutateur privé pour la propriété Adresse qui attribue une valeur à l'attribut _Adresse
        }

        public int Statut
        {
            get { return _Statut; } // Accesseur pour la propriété Statut qui retourne la valeur de l'attribut _Statut
            private set { _Statut = value; } // Mutateur privé pour la propriété Statut qui attribue une valeur à l'attribut _Statut
        }

        #endregion

        #region Constructeurs

        /// <summary>
        /// Constructeur permettant la création d'un membre complet
        /// </summary>
        /// <param name="pseudo">Le pseudo du membre</param>
        /// <param name="mdp">Le mot de passe du membre</param>
        /// <param name="nom">Le nom du membre</param>
        /// <param name="prenom">Le prénom du membre</param>
        /// <param name="email">L'email du membre</param>
        /// <param name="civilite">La civilité du membre</param>
        /// <param name="ville">La ville du membre</param>
        /// <param name="codePostal">Le code postal du membre</param>
        /// <param name="adresse">L'adresse du membre</param>
        /// <param name="statut">Le statut du membre</param>
        public Membre(string pseudo, string mdp, string nom, string prenom, string email, string civilite, string ville, string codePostal, string adresse, int statut)
        {
            _Pseudo = pseudo;
            _Mdp = mdp;
            _Nom = nom;
            _Prenom = prenom;
            _Email = email;
            _Civilite = civilite;
            _Ville = ville;
            _CodePostal = codePostal;
            _Adresse = adresse;
            _Statut = statut;
        }

        /// <summary>
        /// Constructeur permettant la connexion de l'utilisateur
        /// </summary>
        /// <param name="pseudo">Le pseudo de l'utilisateur</param>
        /// <param name="mdp">Le mot de passe de l'utilisateur</param>
        public Membre(string pseudo, string mdp)
        {
            _Pseudo = pseudo;
            _Mdp = mdp;
        }

        /// <summary>
        /// Constructeur permettant la connexion de l'utilisateur
        /// </summary>
        /// <param name="id">L'identifiant du membre</param>
        /// <param name="pseudo">Le pseudo du membre</param>
        /// <param name="statut">Le statut du membre</param>
        public Membre(int id, string pseudo, int statut)
        {
            _Id = id;
            _Pseudo = pseudo;
            _Statut = statut;
        }

        #endregion

    }
}
