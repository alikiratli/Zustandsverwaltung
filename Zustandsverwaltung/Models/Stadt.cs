using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Zustandsverwaltung.Models
{
    public class Stadt
    {
        [Key]
        public int StadtId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public int BundeslandId { get; set; }

        [ForeignKey("BundeslandId")]
        public virtual Bundesland Bundesland { get; set; }

        public virtual ICollection<Attraktion> Attraktionen { get; set; } = new List<Attraktion>();

        [NotMapped]
        public double DurchschnittsBewertung => Attraktionen.Any() ?
            Attraktionen.Average(a => a.Bewertung) : 0;
    }
}
