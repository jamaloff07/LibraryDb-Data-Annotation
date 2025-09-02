
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{
    [Table("Categories")]
    public class Category
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }
        
        //Naviqation propetiyi
        public List<Book> Books { get; set; }

    }
}