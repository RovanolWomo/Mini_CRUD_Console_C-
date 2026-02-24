using GestionUtilisateurs.Models;

namespace GestionUtilisateurs.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public void Save(User user);
        public bool UpdateUser(User user);
        public List<User> GetAllUsers();
        public User? GetUserById(long id);
        public User? GetUserByEmail(string email);
        public void DeleteUser(long id);
    }
}
