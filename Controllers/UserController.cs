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

        public bool Running
        {
            get => running;
            set => running = value;
        }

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

        public void DisplayAllUsers()
        {
            Console.Clear();
            List<User> users = _userServiceImplement.GetAllUsers();

            if (users.Count == 0)
            {
                Console.WriteLine("❌ Aucun utilisateur trouvé.");
                return;
            }

            Console.WriteLine("--------LISTE DES UTILISATEURS---------\n");

            foreach (var user in users)
            {
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"{user}");
                Console.WriteLine("─────────────────────────────────────");
            }
        }

        public void CreateUser()
        {
            Console.Clear();
            Console.WriteLine("-----------CREATION D'UN UTILISATEU--------\n");

            Console.Write("Prénom: ");
            string firstName = Console.ReadLine() ?? string.Empty;

            Console.Write("Nom: ");
            string lastName = Console.ReadLine() ?? string.Empty;

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("\n Erreur: Tous les champs sont obligatoires.");
                PressKeyToContinue();
                return;
            }

            if (_userServiceImplement.FindUserByEmail(email) != null)
            {
                Console.WriteLine("\n Erreur: Un utilisateur avec cet email existe déjà.");
                PressKeyToContinue();
                return;
            }

            User newUser = new User
            {
                Id = UserRepositoryImplement.UsersCount,
                FirstName = firstName,
                LastName = lastName,
                Email = email
            };

            _userServiceImplement.CreateUser(newUser);
            Console.WriteLine($"\n Utilisateur créé avec succès! (ID: {newUser.Id})");
            PressKeyToContinue();
        }

        public void FindUserById()
        {
            Console.Clear();
            Console.WriteLine("----------RECHERCHE PAR ID----------\n");

            Console.Write("Entrez l'ID de l'utilisateur: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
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

        public void UpdateUser()
        {
            Console.Clear();
            Console.WriteLine("---------MODIFICATION D'UN UTILISATEUR--------\n");

            Console.Write("Entrez l'ID de l'utilisateur à modifier: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                User? user = _userServiceImplement.FindUserById(id);
                if (user != null)
                {
                    Console.WriteLine($"\nUtilisateur actuel:\n{user}\n");

                    Console.Write("Nouveau prénom (ou Entrée pour garder): ");
                    string firstName = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(firstName))
                        user.FirstName = firstName;

                    Console.Write("Nouveau nom (ou Entrée pour garder): ");
                    string lastName = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(lastName))
                        user.LastName = lastName;

                    Console.Write("Nouvel email (ou Entrée pour garder): ");
                    string email = Console.ReadLine() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        if (_userServiceImplement.FindUserByEmail(email) != null && _userServiceImplement.FindUserByEmail(email)?.Id != id)
                        {
                            Console.WriteLine("\n Erreur: Un utilisateur avec cet email existe déjà.");
                            PressKeyToContinue();
                            return;
                        }
                        user.Email = email;
                    }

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
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                User? user = _userServiceImplement.FindUserById(id);
                if (user != null)
                {
                    Console.WriteLine($"\nUtilisateur à supprimer:\n{user}");
                    Console.Write("\nConfirmez la suppression? (o/n): ");
                    string? confirmation = Console.ReadLine()?.ToLower();

                    if (confirmation == "o" || confirmation == "oui")
                    {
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

        public void PressKeyToContinue()
        {
            Console.WriteLine("Appuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
    }
}
