using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{

    [Table("Teachers")]
    public class Teacher
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }

        [Required]
        [MaxLength(10)]
        public string Surname { get; set; }


        [ForeignKey(nameof(Department))]
        public int DepId { get; set; }



        //Naviqaiton properity
        public Department Department { get; set; }
        public List<T_Card> T_Cards { get; set; }
    }
}