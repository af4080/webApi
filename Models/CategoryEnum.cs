using System.ComponentModel.DataAnnotations;

namespace hmWevAPI.Models
{
    public class CategoryEnum
    {
        [Required]
        public int ID { get; set; }

        public string Name { get; set; }


    }
}
