using hmWevAPI.Data;
using hmWevAPI.Models;

namespace hmWevAPI.Repositories
{
    public class UserRepository
    {
        BigByteContext context = ContextFactory.CreateContext();

        #region User
        //register
        public User? Register(User man)
        {
            var a=context.User.Add(man);
            if (a != null)
            {

                context.SaveChanges();
                return man;
            }
            return null;
        }

        //get
        public List<User>? GetUsers()
        {
            var check = context.User.ToList();
            if (check != null)
            {
               return check;
            }
            return null;

        }

        #endregion
    }
}
