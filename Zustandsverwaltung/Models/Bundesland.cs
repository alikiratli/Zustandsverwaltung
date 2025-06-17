using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zustandsverwaltung.Models
{
    public class Bundesland
    {
        [Key]
        public int BundeslandId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public virtual ICollection<Stadt> Staedte { get; set; } = new List<Stadt>();
    }
}