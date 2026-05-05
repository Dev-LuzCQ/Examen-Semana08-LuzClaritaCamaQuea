using Examen_Semena08_LuzCamaQuea.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Examen_Semena08_LuzCamaQuea.Controllers;

[ApiController]
[Route("")]  // <-- agrega esto

public class ClienteController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClienteController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    // Ejercicio 1: Obtener los Clientes que Tienen un Nombre Específico
    [HttpGet("Ejercicio1/buscar-por-nombre")]
    public async Task<IActionResult> ObtenerPorNombre([FromQuery] string nombre)
    {
        var clientes = await _clienteService.ObtenerPorNombre(nombre);
        return Ok(clientes);
    }

    // Ejercicio 9: Obtener el Cliente con Mayor Número de Pedidos
    [HttpGet("Ejercicio9/cliente-con-mas-pedidos")]
    public async Task<IActionResult> ObtenerClienteConMasPedidos()
    {
        var cliente = await _clienteService.ObtenerClienteConMasPedidos();
        return Ok(cliente);
    }
}