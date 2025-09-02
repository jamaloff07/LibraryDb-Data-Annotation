
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace Library.Entities
{
    [Table("Books")]
    public class Book
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [MaxLength(200)]
        public string Name { get; set; }


        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Sehife sayi 0-dan kicik ola bilmez.")]
        public int Pages { get; set; }


        [Required]
        public DateTime YearPress { get; set; }


        [ForeignKey(nameof(Theme))]
        public int ThemeId { get; set; }


        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }


        [ForeignKey(nameof(Author))]
        public int AuthorId { get; set; }


        [ForeignKey(nameof(Press))]
        public int PressId { get; set; }


        [Required]
        [MaxLength(500)]
        public string Comment { get; set; }


        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Say 0 dan asagi ola bilmez.")]
        public int Quantity { get; set; }



        //Naviqation Properity
        public Theme Theme { get; set; }
        public Category Category { get; set; }
        public Author Author { get; set; }
        public Press Press { get; set; }

        public List<T_Card> T_Cards { get; set; }
        public List<S_Card> S_Cards { get; set; }


    }
}