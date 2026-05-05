using Examen_Semena08_LuzCamaQuea.Models;
using Examen_Semena08_LuzCamaQuea.Models.DTOs;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Examen_Semena08_LuzCamaQuea.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ExamenDbContext _context;
    public OrderRepository(ExamenDbContext context)
    {
        _context = context;
    }

    public Task<List<OrderDetailsDto>> ObtenerDetalleProductosPorOrden(int id)
    {
        var getDetailProduct = _context.Orders
            .Where(x => x.Orderid == id)
            .Select(x => new OrderDetailsDto
            {
                OrdenId = x.Orderid,
                ClienteId = x.Clientid,
                DetallesOrden = x.Orderdetails
            })
            .ToListAsync();

        return getDetailProduct;
    }

    public Task<List<OrderDetailCountDto>> ObtenerCantidadTotalProductosPorOrden(int id)
    {
        var getDetailProductCount = _context.Orders
            .Where(x => x.Orderid == id)
            .Select(x => new OrderDetailCountDto
            {
                CantidadDetalles = x.Orderdetails.Count,
                CantidadProductos = x.Orderdetails.Sum(y => y.Quantity)
            })
            .ToListAsync();

        return getDetailProductCount;
    }

    public async Task<List<OrderDetailsDto>> ObtenerPedidosPorFecha(DateTime fecha)
    {
        var getOrdersDetailByDate = await _context.Orders
            .Where(x => x.Orderdate >= fecha)
            .Select(x => new OrderDetailsDto
            {
                OrdenId = x.Orderid,
                ClienteId = x.Clientid,
                DetallesOrden = x.Orderdetails
            })
            .ToListAsync();
        return getOrdersDetailByDate;
    }

    public async Task<List<PedidoDetalleDto>> ObtenerTodosLosPedidosConDetalles()
    {
        var result = await _context.Orderdetails
            .Where(x => x.Orderid != null)
            .Select(x => new PedidoDetalleDto
            {
                OrdenId = x.Orderid,
                NombreProducto = x.Product.Name,
                Cantidad = x.Quantity
            })
            .ToListAsync();

        return result;
    }

    public async Task<List<PedidoDetalleDto>> ObtenerProductosPorCliente(int clienteId)
    {
        var result = await _context.Orders
            .Where(x => x.Clientid == clienteId)
            .Include(x => x.Orderdetails)
                .ThenInclude(x => x.Product)
            .SelectMany(x => x.Orderdetails)
            .Select(x => new PedidoDetalleDto
            {
                OrdenId = x.Orderid,
                NombreProducto = x.Product.Name,
                Cantidad = x.Quantity
            })
            .ToListAsync();

        return result;
    }

    public async Task<List<ClienteDto>> ObtenerClientesPorProducto(int productoId)
    {
        var result = await _context.Orderdetails
            .Where(x => x.Productid == productoId)
            .Select(x => new ClienteDto
            {
                ClienteId = x.Order.Client.Clientid,
                Nombre = x.Order.Client.Name,
                Correo = x.Order.Client.Email
            })
            .Distinct()
            .ToListAsync();

        return result;
    }
}