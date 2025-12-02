using System.ComponentModel.DataAnnotations;

namespace hmWevAPI.DTO
{


    public class ProudctsDto
    {


        public class ReadProudctDto
        {
            //get proudct
            public string? Description { get; set; }


            public string? Picture { get; set; }

            [Required, MaxLength(20)]
            public string Name { get; set; }

            [Required]
            public int Price { get; set; }


        }
        //get by category
        public class ProudctCategoryDto
        {
            public string? Description { get; set; }


            public string? Picture { get; set; }

            [Required, MaxLength(20)]
            public string Name { get; set; }

            [Required]
            public int Price { get; set; }

            public string Category { get; set; }
        }
        //create proudct
        public class CreateProdDto
        {
            public string? Description { get; set; }

            public int Price { get; set; }

            [Required,MaxLength(30)]  
            public string Name { get; set; }

           public string? Picture { get; set; } 

            public int CategoryId { get; set; }


        }
    }
}
       

   
