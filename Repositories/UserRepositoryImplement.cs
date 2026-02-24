using GestionUtilisateurs.Models;
using GestionUtilisateurs.Repositories.Interfaces;

namespace GestionUtilisateurs.Repositories
{
    public class UserRepositoryImplement : IUserRepository
    {
        private readonly List<User> Users = new List<User>();
        public static int UsersCount { get; set; } = 1;

        public void DeleteUser(long id)
        {
            User? user = Users.Find(u => u.Id == id);
            if(user == null)
            {
                return;
            }else
            {
                Users.Remove(user);
            }
        }

        public List<User> GetAllUsers()
        {
            return Users;
        }

        public User? GetUserByEmail(string Email)
        {
            User? user = Users.Find(u => u.Email == Email);
            return user;
        }

        public User? GetUserById(long id)
        {
            return Users.Find(u => u.Id == id);
        }

        public void Save(User user)
        {
            Users.Add(user);
            UsersCount++;
        }


        public bool UpdateUser(User user)
        {
            if (Users.Find(u => u.Id == user.Id) != null)
            {
                Users.ForEach(u =>
                {
                    if (u.Id == user.Id)
                    {
                        user.UpdatedAt = DateTime.Now;
                        u = user;
                    }
                });
                return true;
            }
            return false;
        }
    }
}
