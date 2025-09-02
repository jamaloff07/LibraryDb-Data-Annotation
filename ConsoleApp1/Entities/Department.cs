using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{
    [Table("Departments")]
    public class Department
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }


        //Naviqation propetirty
        public List<Teacher> Teachers { get; set; }
    }
}