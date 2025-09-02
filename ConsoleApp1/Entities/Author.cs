using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{
    [Table("Authors")]
    public class Author
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }


        [Required]
        [MaxLength(20)]
        public string Surname { get; set; }
        
        
        //Naviqation properity
        public List<Book> Books { get; set; }

    }
}