
using Examen_Semena08_LuzCamaQuea.Models.DTOs;

namespace Examen_Semena08_LuzCamaQuea.Services.Interfaces;

public interface IClienteService
{
    // Ejercicio 1: Obtener los Clientes que Tienen un Nombre Específico
    Task<List<ClienteDto>> ObtenerPorNombre(string nombre);

    // Ejercicio 9: Obtener el Cliente con Mayor Número de Pedidos
    Task<ClienteTopPedidosDto> ObtenerClienteConMasPedidos();
}