using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{

    [Table("T_Cards")]
    public class T_Card
    {

        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Teacher))]
        public int TeacherId { get; set; }

        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }


        [Required]
        public DateTime DateOut { get; set; }

        [Required]
        public DateTime DateIn { get; set; }

        [ForeignKey(nameof(Lib))]
        public int LibId { get; set; }



        //Naviqation property
        public Teacher Teacher { get; set; }
        public Book Book { get; set; }
        public Lib Lib { get; set; }
    }
}