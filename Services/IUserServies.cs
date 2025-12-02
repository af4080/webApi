using hmWevAPI.Models;

namespace hmWevAPI.Services
{
    public interface IUserServies
    {
        List<User>? GetUsers();
        User? Register(User man);
    }
}