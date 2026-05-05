using Examen_Semena08_LuzCamaQuea.Models.DTOs;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Examen_Semena08_LuzCamaQuea.Services.Interfaces;

namespace Examen_Semena08_LuzCamaQuea.Services;

public class ProductoService : IProductoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ProductoDto>> ObtenerProductosPorPrecio(decimal precio)
    {
        return await _unitOfWork.Productos.ObtenerProductosPorPrecio(precio);
    }

    public async Task<ProductoDto?> ObtenerProductoMasCaro()
    {
        return await _unitOfWork.Productos.ObtenerProductoMasCaro();
    }

    public async Task<ProductsMeanDto> ObtenerPromedioDePrecios()
    {
        return await _unitOfWork.Productos.ObtenerPromedioDePrecios();
    }

    public async Task<List<ProductoDto>> ObtenerProductosSinDescripcion()
    {
        return await _unitOfWork.Productos.ObtenerProductosSinDescripcion();
    }
}