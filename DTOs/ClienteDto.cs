namespace Examen_Semena08_LuzCamaQuea.Models.DTOs;

public class ClienteDto
{
    public int ClienteId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;
}

public class ClienteTopPedidosDto
{
    public int ClienteId { get; set; }
    public string Nombre { get; set; } = null!;
    public int TotalPedidos { get; set; }
}