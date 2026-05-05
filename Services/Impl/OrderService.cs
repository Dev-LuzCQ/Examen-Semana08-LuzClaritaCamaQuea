using Examen_Semena08_LuzCamaQuea.Models.DTOs;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Examen_Semena08_LuzCamaQuea.Services.Interfaces;

namespace Examen_Semena08_LuzCamaQuea.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<OrderDetailsDto>> ObtenerDetalleProductosPorOrden(int id)
    {
        return await _unitOfWork.Orders.ObtenerDetalleProductosPorOrden(id);
    }

    public async Task<List<OrderDetailCountDto>> ObtenerCantidadTotalProductosPorOrden(int id)
    {
        return await _unitOfWork.Orders.ObtenerCantidadTotalProductosPorOrden(id);
    }

    public async Task<List<OrderDetailsDto>> ObtenerPedidosPorFecha(DateTime fecha)
    {
        return await _unitOfWork.Orders.ObtenerPedidosPorFecha(fecha);
    }

    public async Task<List<PedidoDetalleDto>> ObtenerTodosLosPedidosConDetalles()
    {
        return await _unitOfWork.Orders.ObtenerTodosLosPedidosConDetalles();
    }

    public async Task<List<PedidoDetalleDto>> ObtenerProductosPorCliente(int clienteId)
    {
        var result = await _unitOfWork.Orders.ObtenerProductosPorCliente(clienteId);
        if (result.Count == 0)
            throw new KeyNotFoundException($"No se encontraron productos vendidos al cliente con Id '{clienteId}'");
        return result;
    }

    public async Task<List<ClienteDto>> ObtenerClientesPorProducto(int productoId)
    {
        var result = await _unitOfWork.Orders.ObtenerClientesPorProducto(productoId);
        if (result.Count == 0)
            throw new KeyNotFoundException($"No se encontraron clientes que hayan comprado el producto con Id '{productoId}'");
        return result;
    }
}