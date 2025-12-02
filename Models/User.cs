using System.ComponentModel.DataAnnotations;

namespace hmWevAPI.Models
{
    public class User
    {
        [Required]
        public int Id { get; set; }
     
        public string Name { get; set; }
        public int password { get; set; }






    }
}
