namespace InstrumentApi.Controllers;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[ApiController]
[Route("api/[controller]")]

public class ProductosController : Controller
    {
    private readonly List<Producto> _productos;

    public ProductosController()
    {
        // Datos de ejemplo
        _productos = new List<Producto>();
        new Producto { Id = 1, Nombre = "Coca Cola", Categoria = "Bebidas" };
            Producto producto = new Producto { Id = 2, Nombre = "Fanta", Categoria = "Bebidas" };
        new Producto { Id = 3, Nombre = "Doritos", Categoria = "Snacks" };
            new Producto { Id = 4, Nombre = "Papitas Lays", Categoria = "Snacks" };
            new Producto { Id = 5, Nombre = "Agua Mineral", Categoria = "Bebidas" };
            }

    // GET api/Empleados/ObtenerProductosConCategoria
    // <summary>
    // Devuelve una lista de productos junto con la categoría a la que pertenecen.
    // </summary>
    [HttpGet("ObtenerProductosConCategoria")]
    public IActionResult GetObtenerProductosConCategoria()
    {
        var resultado = _productos
            .Select(p => new
            {
                Producto = p.Nombre,
                Categoria = p.Categoria
            })
            .ToList();

        return Ok(resultado);
    }

    // -------------------------------------------------------------------------
    // GET api/Empleados/ObtenerProductosQueContienen?palabra=""
    // <summary>
    // Devuelve todos los productos cuyo nombre contenga la palabra indicada.
    // </summary>
    [HttpGet("ObtenerProductosQueContienen")]
    public IActionResult GetObtenerProductosQueContienen([FromQuery] string palabra)
    {
        var resultado = _productos
            .Where(p => p.Nombre.Contains(palabra, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(resultado);
    }
}
  
public class Producto
{
    public int Id { get; internal set; }
    public string Categoria { get; internal set; }
    public string Nombre { get; internal set; }
}