namespace Examen_Semena08_LuzCamaQuea.Models.DTOs;

public class ProductoDto
{
    public int ProductoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }
}

public class ProductsMeanDto
{
    public List<ProductoDto> Productos { get; set; }
    public decimal Promedio { get; set; }
}