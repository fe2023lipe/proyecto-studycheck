using System;
using System.Collections.Generic;

namespace WebGestion.Models
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public int Edad { get; set; }
        public bool Activo { get; set; }

        // --- NUEVAS PROPIEDADES PARA EL PERFIL ---
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; } // "Hombre", "Mujer", "Género no conforme"
        public string FotoPerfilUrl { get; set; } // URL de la imagen
        public string DescripcionCarrera { get; set; } // Por qué estudia la carrera
        // -----------------------------------------

        public Carrera Carrera { get; set; }
        public List<Objetivo> Objetivos { get; set; } = new List<Objetivo>();
        public List<Examen> Examenes { get; set; } = new List<Examen>();

        public Usuario(string nombre, string correo, int edad, bool activo)
        {
            Nombre = nombre;
            Correo = correo;
            Edad = edad;
            Activo = activo;
        }
    }
}