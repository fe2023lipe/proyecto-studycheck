using System;

namespace WebGestion.Models
{
    public class Recordatorio
    {
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime Hora { get; set; }
        public TipoRecordatorio Tipo { get; set; }
        public Prioridad Prioridad { get; set; }

        public Recordatorio() { }

        public Recordatorio(string descripcion, DateTime fecha, DateTime hora, TipoRecordatorio tipo, Prioridad prioridad)
        {
            Descripcion = descripcion;
            Fecha = fecha;
            Hora = hora;
            Tipo = tipo;
            Prioridad = prioridad;
        }
    }
}