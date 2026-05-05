using Examen_Semena08_LuzCamaQuea.Models;
using Examen_Semena08_LuzCamaQuea.Models.DTOs;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Examen_Semena08_LuzCamaQuea.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly ExamenDbContext _context;

    public ClienteRepository(ExamenDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClienteDto>> ObtenerPorNombre(string nombre)
    {
        var client = await _context.Clients
            .Where(x => x.Name.StartsWith(nombre))
            .Select(x => new ClienteDto
            {
                ClienteId = x.Clientid,
                Nombre = x.Name,
                Correo = x.Email
            })
            .ToListAsync();

        return client;
    }

    public async Task<ClienteTopPedidosDto?> ObtenerClienteConMasPedidos()
    {
        var result = await _context.Orders
            .GroupBy(x => new { x.Clientid, x.Client.Name })
            .OrderByDescending(g => g.Count())
            .Select(g => new ClienteTopPedidosDto
            {
                ClienteId = g.Key.Clientid,
                Nombre = g.Key.Name,
                TotalPedidos = g.Count()
            })
            .FirstOrDefaultAsync();

        return result;  
    }
}