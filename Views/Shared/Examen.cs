using System;

namespace WebGestion.Models
{
    public class Examen
    {
        public string Materia { get; set; }
        public DateTime Fecha { get; set; }
        public string Temas { get; set; }
        public string Lugar { get; set; }
        public Prioridad Prioridad { get; set; }
        public Recordatorio Recordatorio { get; set; }

        public Examen() { }
    }
}