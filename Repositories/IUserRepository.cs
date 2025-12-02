using hmWevAPI.Models;

namespace hmWevAPI.Repositories
{
    public interface IUserRepository
    {
        List<User>? GetUsers();
        User? Register(User man);
    }
}