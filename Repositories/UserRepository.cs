using hmWevAPI.Data;
using hmWevAPI.Models;

namespace hmWevAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        //BigByteContext context = ContextFactory.CreateContext();
        private readonly BigByteContext _context;
        public UserRepository(BigByteContext context)
        {
            _context = context;
        }


        #region User
        //register
        public User? Register(User man)
        {
            var a = _context.User.Add(man);
            if (a != null)
            {

                _context.SaveChanges();
                return man;
            }
            return null;
        }

        //get
        public List<User>? GetUsers()
        {
            var check = _context.User.ToList();
            if (check != null)
            {
                return check;
            }
            return null;

        }

        #endregion
    }
}
