namespace MonProjetGotika.Models // Déclaration du namespace MonProjetGotika.Models
{
    public class DetailsCommande // Déclaration de la classe DetailsCommande
    {

        #region Attributs

        private int _IdDetailsCommande; // Déclaration de l'attribut privé _IdDetailsCommande qui stocke l'identifiant des détails de la commande
        private int _IdCommande; // Déclaration de l'attribut privé _IdCommande qui stocke l'identifiant de la commande associée
        private int _IdProduit; // Déclaration de l'attribut privé _IdProduit qui stocke l'identifiant du produit associé aux détails de la commande
        private int _Quantite; // Déclaration de l'attribut privé _Quantite qui stocke la quantité commandée
        private int _Prix; // Déclaration de l'attribut privé _Prix qui stocke le prix des détails de la commande

        #endregion

        #region Propriétés

        public int IdDetailsCommande
        {
            get { return _IdDetailsCommande; } // Accesseur pour la propriété IdDetailsCommande qui retourne la valeur de l'attribut _IdDetailsCommande
            private set { _IdDetailsCommande = value; } // Mutateur privé pour la propriété IdDetailsCommande qui attribue une valeur à l'attribut _IdDetailsCommande
        }

        public int IdCommande
        {
            get { return _IdCommande; } // Accesseur pour la propriété IdCommande qui retourne la valeur de l'attribut _IdCommande
            private set { _IdCommande = value; } // Mutateur privé pour la propriété IdCommande qui attribue une valeur à l'attribut _IdCommande
        }

        public int Id_Produit
        {
            get { return _IdProduit; } // Accesseur pour la propriété Id_Produit qui retourne la valeur de l'attribut _IdProduit
            private set { _IdProduit = value; } // Mutateur privé pour la propriété Id_Produit qui attribue une valeur à l'attribut _IdProduit
        }

        public int Quantite
        {
            get { return _Quantite; } // Accesseur pour la propriété Quantite qui retourne la valeur de l'attribut _Quantite
            private set { _Quantite = value; } // Mutateur privé pour la propriété Quantite qui attribue une valeur à l'attribut _Quantite
        }

        public int Prix
        {
            get { return _Prix; } // Accesseur pour la propriété Prix qui retourne la valeur de l'attribut _Prix
            private set { _Prix = value; } // Mutateur privé pour la propriété Prix qui attribue une valeur à l'attribut _Prix
        }

        #endregion

        #region Constructeur
        /// <summary>
        /// Constructeur permettant la création d'un objet DetailsCommande complet
        /// </summary>
        /// <param name="idDetailsCommande">L'identifiant des détails de la commande</param>
        /// <param name="idCommande">L'identifiant de la commande associée</param>
        /// <param name="idProduit">L'identifiant du produit associé aux détails de la commande</param>
        /// <param name="quantite">La quantité commandée</param>
        /// <param name="prix">Le prix des détails de la commande</param>
        public DetailsCommande(int idDetailsCommande, int idCommande, int idProduit, int quantite, int prix)
        {
            _IdDetailsCommande = idDetailsCommande; // Attribution de la valeur du paramètre idDetailsCommande à l'attribut _IdDetailsCommande
            _IdCommande = idCommande; // Attribution de la valeur du paramètre idCommande à l'attribut _IdCommande
            _IdProduit = idProduit; // Attribution de la valeur du paramètre idProduit à l'attribut _IdProduit
            _Quantite = quantite; // Attribution de la valeur du paramètre quantite à l'attribut _Quantite
            _Prix = prix; // Attribution de la valeur du paramètre prix à l'attribut _Prix
        }

        #endregion
    }
}
