using System;

namespace WebGestion.Models
{
    public class Objetivo
    {
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int Progreso { get; set; }
        public Recordatorio Recordatorio { get; set; }

        public Objetivo() { }
    }
}