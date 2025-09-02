using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Entities
{
    [Table("S_Cards")]
    public class S_Card
    {
        [Key]
        public int Id { get; set; }


        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }


        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }

        [Required]
        public DateTime DateOut { get; set; }

        [Required]
        public DateTime DateIn { get; set; }

        [ForeignKey(nameof(Lib))]
        public int LibId { get; set; }


        //Naviqatipon properity
        public Student Student { get; set; }
        public Book Book { get; set; }
        public Lib Lib { get; set; }
    }
}