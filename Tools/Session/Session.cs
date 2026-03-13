using MonProjetGotika.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonProjetGotika.Tools.Session
{
    public static class Session
    {
        #region Attributs + Auto Prop's

        public static int Id { get; private set; } // Identifiant de l'utilisateur connecté
        public static string Pseudo { get; private set; } // Pseudo de l'utilisateur connecté
        public static int Statut { get; private set; } // Statut de l'utilisateur connecté (administrateur ou non)

        #endregion

        #region Méthodes

        public static void SetUser(Membre User)
        {
            try
            {
                Id = User.Id; // Définit l'identifiant de l'utilisateur avec la valeur fournie
                Pseudo = User.Pseudo; // Définit le pseudo de l'utilisateur avec la valeur fournie
                Statut = User.Statut; // Définit le statut de l'utilisateur avec la valeur fournie
            }
            catch (Exception ex)
            {
                // Gérer l'erreur ici en affichant une boîte de dialogue d'erreur
                MessageBox.Show($"Erreur lors de la définition de l'utilisateur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ClearUser()
        {
            try
            {
                Id = -1; // Réinitialise l'identifiant de l'utilisateur à -1
                Pseudo = string.Empty; // Réinitialise le pseudo de l'utilisateur à une chaîne vide
                Statut = -1; // Réinitialise le statut de l'utilisateur à -1
            }
            catch (Exception ex)
            {
                // Gérer l'erreur ici en affichant une boîte de dialogue d'erreur
                MessageBox.Show($"Erreur lors de la suppression de l'utilisateur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static bool IsAdmin()
        {
            try
            {
                return (Statut == 1); // Vérifie si le statut de l'utilisateur est égal à 1 (administrateur) et renvoie true ou false en conséquence
            }
            catch (Exception ex)
            {
                // Gérer l'erreur ici en affichant une boîte de dialogue d'erreur
                MessageBox.Show($"Erreur lors de la vérification du statut administrateur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // En cas d'erreur, retourne false par défaut
            }
        }

        #endregion
    }
}
