using Examen_Semena08_LuzCamaQuea.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Examen_Semena08_LuzCamaQuea.Controllers;

[ApiController]
[Route("")]  // <-- agrega esto
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // Ejercicio 3: Obtener el Detalle de los Productos en una Orden
    [HttpGet("Ejercicio3/detalle-productos-por-orden/{id}")]
    public async Task<IActionResult> ObtenerDetalleProductosPorOrden([FromRoute] int id)
    {
        var detalle = await _orderService.ObtenerDetalleProductosPorOrden(id);
        return Ok(detalle);
    }

    // Ejercicio 4: Obtener la Cantidad Total de Productos por Orden
    [HttpGet("Ejercicio4/cantidad-total-productos-por-orden/{id}")]
    public async Task<IActionResult> ObtenerCantidadTotalProductosPorOrden([FromRoute] int id)
    {
        var conteo = await _orderService.ObtenerCantidadTotalProductosPorOrden(id);
        return Ok(conteo);
    }

    // Ejercicio 6: Obtener Todos los Pedidos Realizados Después de una Fecha Específica
    [HttpGet("Ejercicio6/pedidos-por-fecha")]
    public async Task<IActionResult> ObtenerPedidosPorFecha([FromQuery] DateTime fecha)
    {
        var pedidos = await _orderService.ObtenerPedidosPorFecha(fecha);
        return Ok(pedidos);
    }

    // Ejercicio 10: Obtener Todos los Pedidos y sus Detalles
    [HttpGet("Ejercicio10/todos-los-pedidos-con-detalles")]
    public async Task<IActionResult> ObtenerTodosLosPedidosConDetalles()
    {
        var pedidos = await _orderService.ObtenerTodosLosPedidosConDetalles();
        return Ok(pedidos);
    }

    // Ejercicio 11: Obtener Todos los Productos Vendidos por un Cliente Específico
    [HttpGet("Ejercicio11/productos-por-cliente/{clienteId}")]
    public async Task<IActionResult> ObtenerProductosPorCliente([FromRoute] int clienteId)
    {
        var productos = await _orderService.ObtenerProductosPorCliente(clienteId);
        return Ok(productos);
    }

    // Ejercicio 12: Obtener Todos los Clientes que Han Comprado un Producto Específico
    [HttpGet("Ejercicio12/clientes-por-producto/{productoId}")]
    public async Task<IActionResult> ObtenerClientesPorProducto([FromRoute] int productoId)
    {
        var clientes = await _orderService.ObtenerClientesPorProducto(productoId);
        return Ok(clientes);
    }
}