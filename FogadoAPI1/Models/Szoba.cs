using FogadoAPI1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FogadoAPI1.Models
{
    [Table("szobak")]
    public class Szoba
    {
        [Key]
        public int Szazon { get; set; }

        [StringLength(6)]
        public string Sznev { get; set; }

        public int Agy { get; set; }
        public int Potagy { get; set; }

        [JsonIgnore]
        public List<Foglalas> Foglalasok { get; set; } = new();
    }
}
