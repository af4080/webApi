using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace hmWevAPI.Models
{

    public class Category
    {
        [Required]  
        public int Id { get; set; }
        [MinLength(3)]
        public CategoryEnum Kind { get; set; }
        public string Name { get; }
        [JsonIgnore]
        public List<Proudct> proudcts { get; set; } = new List<Proudct>();

 

        //public List<SubCategory> subcategories { get; set; }


    }
}
