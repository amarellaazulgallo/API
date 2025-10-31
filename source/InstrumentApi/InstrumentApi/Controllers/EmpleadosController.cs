
using InstrumentApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
public class EmpleadosController;

namespace InstrumentApi.Models
{public class Empleado
    { public int Id { get; set; }
        public string Nombre { get; set; }
        public string Puesto { get; set; }
        public string Pais { get; set; }
        public int Edad { get; set; }
    }
}

namespace InstrumentApi.Controllers
{ /// <summary>
  /// Controlador para gestionar empleados.
  /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {

        // Lista simulada de empleados (como si fuera una base de datos)
        private static readonly List<Empleado> _empleados = new()
        {
            new Empleado { Id = 1, Nombre = "Ana", Puesto = "Manager", Pais = "Argentina", Edad = 45 },
            new Empleado { Id = 2, Nombre = "Luis", Puesto = "Desarrollador", Pais = "Chile", Edad = 30 },
            new Empleado { Id = 3, Nombre = "María", Puesto = "Diseñadora", Pais = "Argentina", Edad = 28 },
            new Empleado { Id = 4, Nombre = "Carlos", Puesto = "Tester", Pais = "Perú", Edad = 35 },
            new Empleado { Id = 5, Nombre = "Lucía", Puesto = "Manager", Pais = "Chile", Edad = 50 }
        };

        // GET api/Empleados/TodosLosEmpleados
        // <summary>
        // Devuelve la lista completa de empleados.
        // </summary>
        [HttpGet("TodosLosEmpleados")]
        public IActionResult GetTodosLosEmpleados()
        {
            return Ok(_empleados);
        }

        // GET api/Empleados/CantidadEmpleados
        // <summary>
        // Devuelve la cantidad total de empleados.
        // </summary>
        [HttpGet("CantidadEmpleados")]
        public IActionResult GetCantidadEmpleados()
        {
            return Ok(_empleados.Count);
        }

        // GET api/Empleados/EmpleadoPorID?empleadoID=5
        
        // <summary>
        // Devuelve un empleado por su ID.
        // </summary>
        [HttpGet("EmpleadoPorID")]
        public IActionResult GetEmpleadoPorID(int empleadoID)
        {
            var empleado = _empleados.FirstOrDefault(e => e.Id == empleadoID);
            if (empleado == null)
                return NotFound($"No se encontró un empleado con ID {empleadoID}");

            return Ok(empleado);
        }

        // GET api/Empleados/EmpleadosPorNombre?nombreEmpleado=Ana
        // <summary>
        // Devuelve el empleado cuyo nombre coincide con el valor ingresado.
        // </summary>
        [HttpGet("EmpleadosPorNombre")]
        public IActionResult GetEmpleadosPorNombre(string nombreEmpleado)
        {
            var empleados = _empleados
                .Where(e => e.Nombre.ToLower() == nombreEmpleado.ToLower())
                .ToList();

            if (!empleados.Any())
                return NotFound($"No se encontró ningún empleado con nombre {nombreEmpleado}");

            return Ok(empleados);
        }

        // GET api/Empleados/IDempleadoPorTitulo?titulo=Manager
        // <summary>
        // Devuelve el empleado que ocupa el puesto indicado.
        // </summary>
        [HttpGet("IDempleadoPorTitulo")]
        public IActionResult GetIDempleadoPorTitulo(string titulo)
        {
            var empleados = _empleados
                .Where(e => e.Puesto.ToLower() == titulo.ToLower())
                .ToList();

            if (!empleados.Any())
                return NotFound($"No hay empleados con el puesto {titulo}");

            return Ok(empleados);
        }

        // GET api/Empleados/EmpleadoPorPais?country=Argentina
        //<summary>
        //Devuelve un empleado que viva en el país especificado.
        // </summary>
        [HttpGet("EmpleadoPorPais")]
        public IActionResult GetEmpleadoPorPais(string country)
        {
            var empleado = _empleados.FirstOrDefault(e => e.Pais.ToLower() == country.ToLower());
            if (empleado == null)
                return NotFound($"No se encontró ningún empleado en {country}");

            return Ok(empleado);
        }

        // GET api/Empleados/TodosLosEmpleadosPorPais?country=Argentina
        // <summary>
        // Devuelve todos los empleados de un país determinado.
        // </summary>
        [HttpGet("TodosLosEmpleadosPorPais")]
        public IActionResult GetTodosLosEmpleadosPorPais(string country)
        {
            var empleados = _empleados
                .Where(e => e.Pais.ToLower() == country.ToLower())
                .ToList();

            if (!empleados.Any())
                return NotFound($"No hay empleados en {country}");

            return Ok(empleados);
        }

        // GET api/Empleados/ElEmpleadoMasGrande
        // <summary>
        // Devuelve el empleado de mayor edad.
        // </summary>
        [HttpGet("ElEmpleadoMasGrande")]
        public IActionResult GetElEmpleadoMasGrande()
        {
            var mayor = _empleados.OrderByDescending(e => e.Edad).FirstOrDefault();
            return Ok(mayor);
        }

        // GET api/Empleados/CantidadEmpleadosPorTitulos
        // <summary>
        // Devuelve una lista con la cantidad de empleados agrupados por cada título (puesto).
        // </summary>
        [HttpGet("CantidadEmpleadosPorTitulos")]
        public IActionResult GetCantidadEmpleadosPorTitulos()
        {
            var resultado = _empleados
                .GroupBy(e => e.Puesto)
                .Select(g => new
                {
                    Puesto = g.Key,
                    Cantidad = g.Count()
                })
                .ToList();

            return Ok(resultado);
        }

    }
}

