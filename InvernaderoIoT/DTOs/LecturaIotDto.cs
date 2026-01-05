namespace InvernaderoIoT.DTOs
{
    public class LecturaIotDto
    {
        public int CultivoId { get; set; }
        public float TemperaturaAmbiental { get; set; }
        public float HumedadAmbiental { get; set; }
        public float HumedadSustrato { get; set; }
        public float HumedadCanopia { get; set; } // Requisito RF.APL.02
        public float HumedadSueloBajo { get; set; } // Requisito RF.APL.02
        public float PhSustrato { get; set; }
        public float Luminosidad { get; set; }
    }
}