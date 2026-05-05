
using Examen_Semena08_LuzCamaQuea.Models.DTOs;

namespace Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;

public interface IProductoRepository
{
    // Ejercicio 2: Obtener los Productos con Precio Mayor a un Valor Específico
    Task<List<ProductoDto>> ObtenerProductosPorPrecio(decimal precio);

    // Ejercicio 5: Obtener el Producto Más Caro
    Task<ProductoDto?> ObtenerProductoMasCaro();

    // Ejercicio 7: Obtener el Promedio de Precio de los Productos
    Task<ProductsMeanDto> ObtenerPromedioDePrecios();

    // Ejercicio 8: Obtener Todos los Productos que No Tienen Descripción
    Task<List<ProductoDto>> ObtenerProductosSinDescripcion();

    decimal Average();
}