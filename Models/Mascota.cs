using System.ComponentModel.DataAnnotations;

namespace clase_4_tarea_3.Models
{
    public class Mascota
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Especie { get; set; }

        public string Raza { get; set; }

        public int Edad { get; set; }

        [Required]
        public string NombreDueno { get; set; }
    }
}