namespace Examen_Semena08_LuzCamaQuea.Models.DTOs;

public class OrderDetailsDto
{
    public int OrdenId { get; set; }
    public int ClienteId { get; set; }
    public virtual ICollection<Orderdetail> DetallesOrden { get; set; } = new List<Orderdetail>();
}

public class OrderDetailCountDto
{
    public int CantidadDetalles { get; set; }
    public int CantidadProductos { get; set; }
}

public class PedidoDetalleDto
{
    public int OrdenId { get; set; }
    public string NombreProducto { get; set; } = null!;
    public int Cantidad { get; set; }
}