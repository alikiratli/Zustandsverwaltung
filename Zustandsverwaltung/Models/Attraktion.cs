using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Zustandsverwaltung.Models
{
    public class Attraktion
    {
        [Key]
        public int AttraktionId { get; set; }

        [Required(ErrorMessage = "Der Name ist erforderlich")]
        [StringLength(50)]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Die Anschrift ist erforderlich")]
        [StringLength(50)]
        [Display(Name = "Anschrift")]
        public string Anschrift { get; set; }

        [Required]
        [Range(1, 10, ErrorMessage = "Die Bewertung muss zwischen 1 und 10 liegen")]
        [Display(Name = "Bewertung")]
        public int Bewertung { get; set; }

        [StringLength(255)]
        [Display(Name = "Homepage")]
        public string Url { get; set; }

        public int StadtId { get; set; }

        [ForeignKey("StadtId")]
        public virtual Stadt Stadt { get; set; }
    }
}
