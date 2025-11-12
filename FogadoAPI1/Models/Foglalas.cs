using FogadoAPI1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FogadoAPI1.Models
{
    [Table("foglalasok")]
    public class Foglalas
    {
        [Key]
        public int Fsorsz { get; set; }
        public int Vendeg { get; set; }
        public int Szoba { get; set; }

        public DateTime Erk { get; set; }
        public DateTime Tav { get; set; }
        public int Fo { get; set; }

        public Vendeg VendegRef { get; set; }
        public Szoba SzobaRef { get; set; }
    }
}
