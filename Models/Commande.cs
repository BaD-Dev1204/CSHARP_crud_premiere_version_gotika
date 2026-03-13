namespace MonProjetGotika.Models // Déclaration du namespace MonProjetGotika.Models
{
    public class Commande // Déclaration de la classe Commande
    {
        #region Attributs

        private int _IdCommande; // Déclaration de l'attribut privé _IdCommande qui stocke l'identifiant de la commande
        private int _IdMembre; // Déclaration de l'attribut privé _IdMembre qui stocke l'identifiant du membre associé à la commande
        private int _Montant; // Déclaration de l'attribut privé _Montant qui stocke le montant de la commande
        private string _Date; // Déclaration de l'attribut privé _Date qui stocke la date de la commande
        private string _Etat; // Déclaration de l'attribut privé _Etat qui stocke l'état de la commande

        #endregion

        #region Propriétés

        public int IdCommande
        {
            get { return _IdCommande; } // Accesseur pour la propriété IdCommande qui retourne la valeur de l'attribut _IdCommande
            private set { _IdCommande = value; } // Mutateur privé pour la propriété IdCommande qui attribue une valeur à l'attribut _IdCommande
        }

        public int IdMembre
        {
            get { return _IdMembre; } // Accesseur pour la propriété IdMembre qui retourne la valeur de l'attribut _IdMembre
            private set { _IdMembre = value; } // Mutateur privé pour la propriété IdMembre qui attribue une valeur à l'attribut _IdMembre
        }

        public int Montant
        {
            get { return _Montant; } // Accesseur pour la propriété Montant qui retourne la valeur de l'attribut _Montant
            private set { _Montant = value; } // Mutateur privé pour la propriété Montant qui attribue une valeur à l'attribut _Montant
        }

        public string Date
        {
            get { return _Date; } // Accesseur pour la propriété Date qui retourne la valeur de l'attribut _Date
            private set { _Date = value; } // Mutateur privé pour la propriété Date qui attribue une valeur à l'attribut _Date
        }

        public string Etat
        {
            get { return _Etat; } // Accesseur pour la propriété Etat qui retourne la valeur de l'attribut _Etat
            private set { _Etat = value; } // Mutateur privé pour la propriété Etat qui attribue une valeur à l'attribut _Etat
        }

        #endregion

        #region Constructeur

        /// <summary>
        /// Constructeur permettant la création d'une commande complète
        /// </summary>
        /// <param name="idCommande">L'identifiant de la commande</param>
        /// <param name="idMembre">L'identifiant du membre associé à la commande</param>
        /// <param name="montant">Le montant de la commande</param>
        /// <param name="date">La date d'enregistrement de la commande</param>
        /// <param name="etat">L'état de la commande</param>
        public Commande(int idCommande, int idMembre, int montant, string date, string etat)
        {
            _IdCommande = idCommande; // Attribution de la valeur du paramètre idCommande à l'attribut _IdCommande
            _IdMembre = idMembre; // Attribution de la valeur du paramètre idMembre à l'attribut _IdMembre
            _Montant = montant; // Attribution de la valeur du paramètre montant à l'attribut _Montant
            _Date = date; // Attribution de la valeur du paramètre date à l'attribut _Date
            _Etat = etat; // Attribution de la valeur du paramètre etat à l'attribut _Etat
        }

        #endregion
    }
}
