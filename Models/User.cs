using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateurs.Models
{
    // Je suis le modèle User. Je représente un utilisateur dans le système
    // avec ses propriétés essentielles comme l'ID, le nom, le prénom et l'email.
    public class User
    {
        public long Id { get; set; }
        
        public string FirstName { get; set; } = string.Empty;
        
        public string LastName { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; } = DateTime.Now;
        
        public DateTime UpdatedAt {  get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"Nom: {FirstName} | Prénom: {LastName} | Email: {Email} | Créé le: {CreatedAt} | Modifié le: {UpdatedAt}";
        }
    }
}
