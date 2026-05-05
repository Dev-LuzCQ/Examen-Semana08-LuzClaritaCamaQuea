using Examen_Semena08_LuzCamaQuea.Models.DTOs;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Examen_Semena08_LuzCamaQuea.Services.Interfaces;

namespace Examen_Semena08_LuzCamaQuea.Services;

public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ClienteDto>> ObtenerPorNombre(string nombre)
    {
        return await _unitOfWork.Clientes.ObtenerPorNombre(nombre);
    }

    public async Task<ClienteTopPedidosDto> ObtenerClienteConMasPedidos()
    {
        var result = await _unitOfWork.Clientes.ObtenerClienteConMasPedidos();
        if (result == null)
            throw new KeyNotFoundException("No se encontraron pedidos registrados");
        return result;
    }
}