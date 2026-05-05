
using Examen_Semena08_LuzCamaQuea.Models.DTOs;

namespace Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;

public interface IOrderRepository
{
    // Ejercicio 3: Obtener el Detalle de los Productos en una Orden
    Task<List<OrderDetailsDto>> ObtenerDetalleProductosPorOrden(int id);

    // Ejercicio 4: Obtener la Cantidad Total de Productos por Orden
    Task<List<OrderDetailCountDto>> ObtenerCantidadTotalProductosPorOrden(int id);

    // Ejercicio 6: Obtener Todos los Pedidos Realizados Después de una Fecha Específica
    Task<List<OrderDetailsDto>> ObtenerPedidosPorFecha(DateTime fecha);

    // Ejercicio 10: Obtener Todos los Pedidos y sus Detalles
    Task<List<PedidoDetalleDto>> ObtenerTodosLosPedidosConDetalles();

    // Ejercicio 11: Obtener Todos los Productos Vendidos por un Cliente Específico
    Task<List<PedidoDetalleDto>> ObtenerProductosPorCliente(int clienteId);

    // Ejercicio 12: Obtener Todos los Clientes que Han Comprado un Producto Específico
    Task<List<ClienteDto>> ObtenerClientesPorProducto(int productoId);
}