namespace WebGestion.Models
{
    public class Carrera
    {
        public string Semestre { get; set; }
        public string Encargado { get; set; }
        public string Dificultad { get; set; }
        public int Tiempo { get; set; }
        public string Malla { get; set; }

        // AGREGADO: Esta propiedad es necesaria para el Perfil
        public string Especializacion { get; set; }

        public Carrera() { }

        public Carrera(string semestre, string encargado, string dificultad, int tiempo, string malla, string especializacion)
        {
            Semestre = semestre;
            Encargado = encargado;
            Dificultad = dificultad;
            Tiempo = tiempo;
            Malla = malla;
            Especializacion = especializacion;
        }
    }
}