using GestionUtilisateurs.Controllers;
using GestionUtilisateurs.Services;

namespace GestionUtilisateurs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            UserServiceImplement userServiceImplement = new();
            UserController userController = new(userServiceImplement);

            userController.Running = true;

            while (userController.Running)
            {
                userController.DisplayMenu();

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            userController.DisplayAllUsers();
                            userController.PressKeyToContinue();
                            break;

                        case 2:
                            userController.CreateUser();
                            break;

                        case 3:
                            userController.FindUserById();
                            break;

                        case 4:
                            userController.UpdateUser();
                            break;

                        case 5:
                            userController.DeleteUser();
                            break;

                        case 0:
                            userController.Running = false;
                            Console.Clear();
                            Console.WriteLine("Au revoir!");
                            break;

                        default:
                            Console.WriteLine(" Option invalide. Veuillez réessayer.");
                            System.Threading.Thread.Sleep(1500);
                            break;
                    }
                }
                else
                {
                    Console.WriteLine(" Erreur: Veuillez entrer un nombre valide.");
                    System.Threading.Thread.Sleep(1500);
                }
            }
        }
    }
}