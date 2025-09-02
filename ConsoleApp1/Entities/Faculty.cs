
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace Library.Entities
{
    [Table("Faculties")]
    public class Faculty
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }



        //Naviqation prop[erti
        public List<Group> Groups { get; set; }


    }
}