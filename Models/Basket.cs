using System.ComponentModel.DataAnnotations;

namespace hmWevAPI.Models
{
    public class Basket
    {

        [Required]
        public int Id { get; set; }

        public int userId { get; set; }
        public User user{ get; set; }
        //many to one
        public int proudctID { get; set; }
        public Proudct proudcts { get; set; }


    }
}
