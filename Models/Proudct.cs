using System.ComponentModel.DataAnnotations;

namespace hmWevAPI.Models
{
    public class Proudct
    {


        [Required]
        public int Id { get; init; }
        public string? Description { get; set; }

    

        public string? Picture { get; set; }

        [Required,MaxLength(20)]
        public string Name { get; set; }

        [Required]
        public int Price { get; set; }
    
        public int categoryId { get; set; }
        
        public Category category { get; set; }

        public bool IsDeleted { get; set; }=false;






    }
}
