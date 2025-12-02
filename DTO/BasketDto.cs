using System.ComponentModel.DataAnnotations;
using hmWevAPI.Models;

namespace hmWevAPI.DTO
{
    public class BasketDto
    {

        public class createBasketDto
        {
          [Required]
          public int userId { get; set; }
          [Required]
          public int proudctID { get; set; }
        }
     
       
    }

}
