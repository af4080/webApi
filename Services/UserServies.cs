using hmWevAPI.Data;
using hmWevAPI.Models;
using hmWevAPI.Repositories;

namespace hmWevAPI.Services
{
    public class UserServies : IUserServies
    {
        private readonly IUserRepository _repository;

        public UserServies(IUserRepository userRepository)
        {
            _repository = userRepository;
        }
        #region user

        //register
        public User? Register(User man)
        {
            return _repository.Register(man);
        }
        //get
        public List<User>? GetUsers()
        {
            return _repository.GetUsers();

        }


        #endregion
    }
}
