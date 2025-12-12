namespace WebGestion.Models
{
    public class Informatica : Carrera
    {
        public string Lenguaje { get; set; }

        public Informatica() { }

        // El constructor recibe todo y pasa los datos comunes a la base (Carrera)
        public Informatica(string semestre, string encargado, string dificultad, int tiempo, string malla, string lenguaje, string especializacion)
            : base(semestre, encargado, dificultad, tiempo, malla, especializacion)
        {
            Lenguaje = lenguaje;
        }
    }
}