using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WebGestion.Models;

namespace WebGestion.Controllers
{
    public class DashboardController : Controller
    {
        // TRUCO: Usamos 'static' para que los datos no se borren al cambiar de página
        private static Usuario _usuarioActual;

        public DashboardController()
        {
            // Solo creamos los datos falsos si no existen aún
            if (_usuarioActual == null)
            {
                _usuarioActual = GenerarDatosIniciales();
            }
        }

        // 1. DASHBOARD
        public IActionResult Index()
        {
            return View(_usuarioActual);
        }

        // 2. MISIONES (LISTA)
        public IActionResult Misiones()
        {
            var pendientes = _usuarioActual.Examenes
                                .Where(e => e.Fecha >= DateTime.Now)
                                .OrderBy(e => e.Fecha)
                                .ToList();
            return View(pendientes);
        }

        // 3. AGREGAR EVALUACIÓN (VISTA)
        [HttpGet]
        public IActionResult CrearExamen()
        {
            return View();
        }

        // 4. AGREGAR EVALUACIÓN (GUARDAR)
        [HttpPost]
        public IActionResult CrearExamen(string materia, DateTime fecha, string lugar, string temas, Prioridad prioridad)
        {
            Examen nuevo = new Examen
            {
                Materia = materia,
                Fecha = fecha,
                Lugar = lugar,
                Temas = temas,
                Prioridad = prioridad
            };

            _usuarioActual.Examenes.Add(nuevo);
            return RedirectToAction("Misiones");
        }

        // 5. PERFIL DE USUARIO (¡ESTO FALTABA PARA EL PASO 4!)
        public IActionResult Perfil()
        {
            return View(_usuarioActual);
        }

        // OTROS MÉTODOS
        public IActionResult Evaluaciones() { return View(new List<EvaluacionPasada>()); }
        public IActionResult Calendario() { return View(_usuarioActual.Examenes); }

        // GENERADOR DE DATOS INICIALES
        private Usuario GenerarDatosIniciales()
        {
            Usuario u = new("StudyCheck", "a@correo.com", 22, true);

            // --- DATOS DEL PERFIL (NECESARIOS PARA LA VISTA PERFIL) ---
            u.FechaNacimiento = new DateTime(2002, 5, 20);
            u.Genero = "Hombre"; // Opciones: Hombre, Mujer, No binario
            u.FotoPerfilUrl = "https://via.placeholder.com/200"; // Imagen por defecto
            u.DescripcionCarrera = "Me apasiona la tecnología y cómo el software puede solucionar problemas reales. Estoy enfocado en aprender desarrollo web y arquitecturas modernas.";
            // -----------------------------------------------------------

            u.Carrera = new Informatica("2025-2", "Dra. Soto", "Mata Neuronas", 6, "Plan 2024", "Estudiante", "Ing. Informática");

            u.Examenes = new List<Examen>
            {
                new Examen { Materia = "Inglés Técnico", Fecha = DateTime.Now.AddDays(1), Temas = "Vocab", Lugar = "Sala 101", Prioridad = Prioridad.Alta },
                new Examen { Materia = "Cálculo II", Fecha = DateTime.Now.AddDays(3), Temas = "Integrales", Lugar = "Sala 302", Prioridad = Prioridad.Alta }
            };
            return u;
        }
    }

    public class EvaluacionPasada { public string Materia { get; set; } public double Nota { get; set; } public int Creditos { get; set; } }
}