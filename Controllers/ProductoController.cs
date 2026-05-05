using Examen_Semena08_LuzCamaQuea.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Examen_Semena08_LuzCamaQuea.Controllers;

[ApiController]
[Route("")]  // <-- agrega esto
public class ProductoController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductoController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    // Ejercicio 2: Obtener los Productos con Precio Mayor a un Valor Específico
    [HttpGet("Ejercicio2/productos-por-precio")]
    public async Task<IActionResult> ObtenerProductosPorPrecio([FromQuery] decimal precio)
    {
        var productos = await _productoService.ObtenerProductosPorPrecio(precio);
        return Ok(productos);
    }

    // Ejercicio 5: Obtener el Producto Más Caro
    [HttpGet("Ejercicio5/producto-mas-caro")]
    public async Task<IActionResult> ObtenerProductoMasCaro()
    {
        var producto = await _productoService.ObtenerProductoMasCaro();
        return Ok(producto);
    }

    // Ejercicio 7: Obtener el Promedio de Precio de los Productos
    [HttpGet("Ejercicio7/promedio-de-precios")]
    public async Task<IActionResult> ObtenerPromedioDePrecios()
    {
        var promedio = await _productoService.ObtenerPromedioDePrecios();
        return Ok(promedio);
    }

    // Ejercicio 8: Obtener Todos los Productos que No Tienen Descripción
    [HttpGet("Ejercicio8/productos-sin-descripcion")]
    public async Task<IActionResult> ObtenerProductosSinDescripcion()
    {
        var productos = await _productoService.ObtenerProductosSinDescripcion();
        return Ok(productos);
    }
}