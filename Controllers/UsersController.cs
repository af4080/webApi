using hmWevAPI.Models;
using hmWevAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hmWevAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
      private readonly IUserServies _userServies;

        public UsersController(IUserServies userServies)
        {
            _userServies = userServies;
        }

        [HttpGet]
        public IActionResult getUsers()
        {
           
            return Ok(_userServies.GetUsers());
        }
        [HttpPost]

        public IActionResult createUsers([FromBody] User user)
        {
            try
            {
                return Ok(_userServies.Register(user));

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
    }
}
