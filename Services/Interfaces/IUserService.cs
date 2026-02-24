using GestionUtilisateurs.Models;

namespace GestionUtilisateurs.Services.Interfaces
{
    public interface IUserService
    {
        public void CreateUser(User user);
        public User? FindUserById(int Id);
        public User? FindUserByEmail(string Email);
        public List<User> GetAllUsers();
        public void DeleteUser(int Id);
        public void UpdateUser(User user);
    }
}
