using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{
    [Table("Presses")]
    public class Press
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }
        
        
        //Naviqaiton proerty
        public List<Book> Books { get; set; }

    }
}