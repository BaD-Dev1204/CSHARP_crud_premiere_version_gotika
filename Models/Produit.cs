namespace MonProjetGotika.Models // Déclare un nouveau namespace MonProjetGotika.Models
{
    public class Produit // Déclare une nouvelle classe Produit
    {
        #region Attributs // Définit une région nommée Attributs

        private int _IdProduit; // Déclare un attribut privé de type int nommé _IdProduit
        private string _Reference; // Déclare un attribut privé de type string nommé _Reference
        private string _Categorie; // Déclare un attribut privé de type string nommé _Categorie
        private string _Titre; // Déclare un attribut privé de type string nommé _Titre
        private string _Description; // Déclare un attribut privé de type string nommé _Description
        private string _Couleur; // Déclare un attribut privé de type string nommé _Couleur
        private string _Taille; // Déclare un attribut privé de type string nommé _Taille
        private string _Public; // Déclare un attribut privé de type string nommé _Public
        private string _Photo; // Déclare un attribut privé de type string nommé _Photo
        private int _Prix; // Déclare un attribut privé de type int nommé _Prix
        private int _Stock; // Déclare un attribut privé de type int nommé _Stock

        #endregion

        #region Propriétés // Définit une région nommée Propriétés

        public int IdProduit
        {
            get { return _IdProduit; } // Obtient la valeur de _IdProduit
            private set { _IdProduit = value; } // Définit la valeur de _IdProduit (accessible en interne)
        }

        public string Reference
        {
            get { return _Reference; } // Obtient la valeur de _Reference
            private set { _Reference = value; } // Définit la valeur de _Reference (accessible en interne)
        }

        public string Categorie
        {
            get { return _Categorie; } // Obtient la valeur de _Categorie
            private set { _Categorie = value; } // Définit la valeur de _Categorie (accessible en interne)
        }

        public string Titre
        {
            get { return _Titre; } // Obtient la valeur de _Titre
            private set { _Titre = value; } // Définit la valeur de _Titre (accessible en interne)
        }

        public string Description
        {
            get { return _Description; } // Obtient la valeur de _Description
            private set { _Description = value; } // Définit la valeur de _Description (accessible en interne)
        }

        public string Couleur
        {
            get { return _Couleur; } // Obtient la valeur de _Couleur
            private set { _Couleur = value; } // Définit la valeur de _Couleur (accessible en interne)
        }

        public string Taille
        {
            get { return _Taille; } // Obtient la valeur de _Taille
            private set { _Taille = value; } // Définit la valeur de _Taille (accessible en interne)
        }

        public string Public
        {
            get { return _Public; } // Obtient la valeur de _Public
            private set { _Public = value; } // Définit la valeur de _Public (accessible en interne)
        }

        public string Photo
        {
            get { return _Photo; } // Obtient la valeur de _Photo
            private set { _Photo = value; } // Définit la valeur de _Photo (accessible en interne)
        }

        public int Prix
        {
            get { return _Prix; } // Obtient la valeur de _Prix
            private set { _Prix = value; } // Définit la valeur de _Prix (accessible en interne)
        }

        public int Stock
        {
            get { return _Stock; } // Obtient la valeur de _Stock
            private set { _Stock = value; } // Définit la valeur de _Stock (accessible en interne)
        }

        #endregion

        #region Constructeur // Définit une région nommée Constructeur

        public Produit(int idProduit, string reference, string categorie, string titre, string description, string couleur, string taille, string publicValue, string photo, int prix, int stock)
        {
            _IdProduit = idProduit; // Affecte la valeur de idProduit à _IdProduit
            _Reference = reference; // Affecte la valeur de reference à _Reference
            _Categorie = categorie; // Affecte la valeur de categorie à _Categorie
            _Titre = titre; // Affecte la valeur de titre à _Titre
            _Description = description; // Affecte la valeur de description à _Description
            _Couleur = couleur; // Affecte la valeur de couleur à _Couleur
            _Taille = taille; // Affecte la valeur de taille à _Taille
            _Public = publicValue; // Affecte la valeur de publicValue à _Public
            _Photo = photo; // Affecte la valeur de photo à _Photo
            _Prix = prix; // Affecte la valeur de prix à _Prix
            _Stock = stock; // Affecte la valeur de stock à _Stock
        }

        #endregion
    }
}
