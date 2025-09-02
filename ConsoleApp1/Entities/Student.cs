
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{
    [Table("Students")]
    public class Student
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }



        [Required]
        [MaxLength(10)]
        public string Surname { get; set; }

        [Required]
        public int Term { get; set; }


        [ForeignKey(nameof(Group))]
        public int GroupId { get; set; }
        
        //Naviqaon properity
        public Group Group { get; set; }
        public List<S_Card> S_Cards { get; set; }
    }
}