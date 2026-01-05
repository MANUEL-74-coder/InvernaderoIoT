using System.ComponentModel.DataAnnotations;

namespace InvernaderoIoT.Models
{
    public class LecturaSensor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CultivoId { get; set; } // RF.APL.09: Identifica la mesa/especie

        // Variables ambientales y de sustrato (RF.ENT.01)
        public float TemperaturaAmbiental { get; set; }
        public float HumedadAmbiental { get; set; }
        public float HumedadSustrato { get; set; }

        // Requisitos específicos de altura (RF.APL.02)
        public float HumedadCanopia { get; set; }
        public float HumedadSueloBajo { get; set; }

        public float PhSustrato { get; set; } // pH del sustrato
        public float Luminosidad { get; set; }

        // Registro automático de tiempo (RF.APL.03)
        // Cambia esto en tu modelo:
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }
}