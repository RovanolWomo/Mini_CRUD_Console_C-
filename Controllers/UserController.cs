using GestionUtilisateurs.Models;
using GestionUtilisateurs.Repositories;
using GestionUtilisateurs.Services;

namespace GestionUtilisateurs.Controllers
{
    public class UserController
    {
        private UserServiceImplement _userServiceImplement;
        private int _action;
        public int Action
        {
            get => _action;
            set => _action = value;
        }

        private bool running = false;

        public UserController(UserServiceImplement userServiceImplement)
        {
            _userServiceImplement = userServiceImplement;
        }

        // Je contrôle l'état d'exécution de l'application (en cours ou arrêtée).
        public bool Running
        {
            get => running;
            set => running = value;
        }

        /// Je affiche le menu principal avec les options disponibles.
        public void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("------------GESTION DES UTILISATEURS--------");
            Console.WriteLine("\n1. Afficher tous les utilisateurs");
            Console.WriteLine("2. Créer un nouvel utilisateur");
            Console.WriteLine("3. Rechercher un utilisateur par ID");
            Console.WriteLine("4. Modifier un utilisateur");
            Console.WriteLine("5. Supprimer un utilisateur");
            Console.WriteLine("0. Quitter");
            Console.WriteLine("\n─────────────────────────────────────");
            Console.Write("Choisissez une option: ");
        }

        // Je affiche tous les utilisateurs disponibles dans le système.
        // Si aucun utilisateur n'existe, je montre un message approprié.
        public void DisplayAllUsers()
        {
            Console.Clear();
            
            // Je récupère tous les utilisateurs du service
            List<User> users = _userServiceImplement.GetAllUsers();

            // Je vérifie s'il y a des utilisateurs à afficher
            if (users.Count == 0)
            {
                Console.WriteLine("❌ Aucun utilisateur trouvé.");
                return;
            }

            Console.WriteLine("--------LISTE DES UTILISATEURS---------\n");

            // Je affiche chaque utilisateur avec ses détails
            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"{user}");
                Console.WriteLine("─────────────────────────────────────");
            }
        }

        // Je crée un nouvel utilisateur en demandant les informations requises.
        // Je valide les données avant de créer l'utilisateur.
        public void CreateUser()
        {
            Console.Clear();
            Console.WriteLine("-----------CREATION D'UN UTILISATEU--------\n");

            // Je collecte le prénom
            Console.Write("Prénom: ");
            string firstName = Console.ReadLine() ?? string.Empty;

            // Je collecte le nom
            Console.Write("Nom: ");
            string lastName = Console.ReadLine() ?? string.Empty;

            // Je collecte l'email
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;

            // Je valide que tous les champs sont remplis
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("\n Erreur: Tous les champs sont obligatoires.");
                PressKeyToContinue();
                return;
            }

            // Je vérife que l'email n'existe pas déjà
            if (_userServiceImplement.FindUserByEmail(email) != null)
            {
                Console.WriteLine("\n Erreur: Un utilisateur avec cet email existe déjà.");
                PressKeyToContinue();
                return;
            }

            // Je crée le nouvel utilisateur
            User newUser = new User
            {
                Id = UserRepositoryImplement.UsersCount,
                FirstName = firstName,
                LastName = lastName,
                Email = email
            };

            // Je demande au service de créer l'utilisateur
            _userServiceImplement.CreateUser(newUser);
            Console.WriteLine($"\n Utilisateur créé avec succès! (ID: {newUser.Id})");
            PressKeyToContinue();
        }

        // Je recherche et affiche un utilisateur spécifique par son ID.
        public void FindUserById()
        {
            Console.Clear();
            Console.WriteLine("----------RECHERCHE PAR ID----------\n");

            Console.Write("Entrez l'ID de l'utilisateur: ");
            
            // Je valide que l'entrée est bien un ID numérique
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                // Je recherche l'utilisateur par son ID
                User? user = _userServiceImplement.FindUserById(id);
                
                if (user != null)
                {
                    Console.WriteLine($"\n Utilisateur trouvé:\n");
                    Console.WriteLine($"ID: {user.Id}");
                    Console.WriteLine($"{user}");
                }
                else
                {
                    Console.WriteLine($"\n Utilisateur avec l'ID {id} non trouvé.");
                }
            }
            else
            {
                Console.WriteLine("\n Erreur: Veuillez entrer un ID valide.");
            }

            PressKeyToContinue();
        }
        // Je modifie un utilisateur existant en demandant les nouvelles informations.
        // Je permets à l'utilisateur de garder les valeurs actuelles s'il ne saisit rien.
        public void UpdateUser()
        {
            Console.Clear();
            Console.WriteLine("---------MODIFICATION D'UN UTILISATEUR--------\n");

            Console.Write("Entrez l'ID de l'utilisateur à modifier: ");
            
            // Je valide l'entrée de l'ID
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                // Je recherche l'utilisateur
                User? user = _userServiceImplement.FindUserById(id);
                
                if (user != null)
                {
                    Console.WriteLine($"\nUtilisateur actuel:\n{user}\n");

                    // Je demande le nouveau prénom
                    Console.Write("Nouveau prénom (ou Entrée pour garder): ");
                    string firstName = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(firstName))
                        user.FirstName = firstName;

                    // Je demande le nouveau nom
                    Console.Write("Nouveau nom (ou Entrée pour garder): ");
                    string lastName = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(lastName))
                        user.LastName = lastName;

                    // Je demande le nouvel email
                    Console.Write("Nouvel email (ou Entrée pour garder): ");
                    string email = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        // Je vérifie que le nouvel email n'existe pas déjà
                        if (_userServiceImplement.FindUserByEmail(email) != null && _userServiceImplement.FindUserByEmail(email)?.Id != id)
                        {
                            Console.WriteLine("\n Erreur: Un utilisateur avec cet email existe déjà.");
                            PressKeyToContinue();
                            return;
                        }
                        user.Email = email;
                    }

                    // Je demande au service de sauvegarder les modifications
                    _userServiceImplement.UpdateUser(user);
                    Console.WriteLine("\n Utilisateur modifié avec succès!");
                }
                else
                {
                    Console.WriteLine($"\n Utilisateur avec l'ID {id} non trouvé.");
                }
            }
            else
            {
                Console.WriteLine("\n Erreur: Veuillez entrer un ID valide.");
            }

            PressKeyToContinue();
        }

        public void DeleteUser()
        {
            Console.Clear();
            Console.WriteLine("-------SUPPRISSION D'UTILISATEUR------\n");

            Console.Write("Entrez l'ID de l'utilisateur à supprimer: ");
            
            // Je valide l'entrée de l'ID
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                // Je recherche l'utilisateur
                User? user = _userServiceImplement.FindUserById(id);
                
                if (user != null)
                {
                    Console.WriteLine($"\nUtilisateur à supprimer:\n{user}");
                    Console.Write("\nConfirmez la suppression? (o/n): ");
                    string? confirmation = Console.ReadLine()?.ToLower();

                    // Je vérifie la confirmation de l'utilisateur
                    if (confirmation == "o" || confirmation == "oui")
                    {
                        // Je demande au service de supprimer l'utilisateur
                        _userServiceImplement.DeleteUser(id);
                        Console.WriteLine(" Utilisateur supprimé avec succès!");
                    }
                    else
                    {
                        Console.WriteLine(" Suppression annulée.");
                    }
                }
                else
                {
                    Console.WriteLine($"\n Utilisateur avec l'ID {id} non trouvé.");
                }
            }
            else
            {
                Console.WriteLine("\n Erreur: Veuillez entrer un ID valide.");
            }

            PressKeyToContinue();
        }
        //Je pause l'exécution et j'attends que l'utilisateur appuie sur une touche.
        public void PressKeyToContinue()
        {
            Console.WriteLine("Appuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
    }
}
