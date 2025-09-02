
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{

    [Table("Groups")]
    public class Group
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }


        [ForeignKey(nameof(Faculty))]
        public int FacultyId { get; set; }


        //Naviqation properity
        public Faculty Faculty { get; set; }

        public List<Student> Students { get; set; }

    }
}