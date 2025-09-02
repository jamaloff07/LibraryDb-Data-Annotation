
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{

    [Table("Libs")]
    public class Lib
    {

        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(10)]
        public string Name { get; set; }


        [Required]
        [MaxLength(10)]
        public string Surname { get; set; }


        //Naviqaion propety
        public List<T_Card> T_Cards { get; set; }
        public List<S_Card> S_Cards { get; set; }

    }
}