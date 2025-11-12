using FogadoAPI1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FogadoAPI1.Models
{
    [Table("vendegek")]
    public class Vendeg
    {
        [Key]
        public int Vsorsz { get; set; }

        [StringLength(16)]
        public string Vnev { get; set; }

        public int Irsz { get; set; }

        [JsonIgnore]
        public List<Foglalas> Foglalasok { get; set; } = new();
    }
}
