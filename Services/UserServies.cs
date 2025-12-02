using hmWevAPI.Data;
using hmWevAPI.Models;
using hmWevAPI.Repositories;

namespace hmWevAPI.Services
{
    public class UserServies
    {
        private readonly UserRepository _repository = new();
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
