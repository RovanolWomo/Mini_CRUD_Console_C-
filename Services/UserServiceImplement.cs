using GestionUtilisateurs.Models;
using GestionUtilisateurs.Repositories;
using GestionUtilisateurs.Services.Interfaces;

namespace GestionUtilisateurs.Services
{
    public class UserServiceImplement : IUserService
    {
        private readonly UserRepositoryImplement _userRepositoryImplement;

        public UserServiceImplement() : this(new UserRepositoryImplement())
        {
        }

        public UserServiceImplement(UserRepositoryImplement userRepositoryImplement)
        {
            _userRepositoryImplement = userRepositoryImplement;
        }

        public void CreateUser(User user)
        {
            _userRepositoryImplement.Save(user);
        }

        public void DeleteUser(int Id)
        {
            _userRepositoryImplement.DeleteUser(Id);
        }

        public User? FindUserByEmail(string Email)
        {
            return _userRepositoryImplement.GetUserByEmail(Email);
        }

        public User? FindUserById(int Id)
        {
            return _userRepositoryImplement.GetUserById(Id);
        }

        public List<User> GetAllUsers()
        {
            return _userRepositoryImplement.GetAllUsers();
        }

        public void UpdateUser(User user)
        {
            _userRepositoryImplement.UpdateUser(user);
        }
    }
}
