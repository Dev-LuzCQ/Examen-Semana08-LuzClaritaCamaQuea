using Examen_Semena08_LuzCamaQuea.Models;
using Examen_Semena08_LuzCamaQuea.Models.DTOs;
using Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Examen_Semena08_LuzCamaQuea.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly ExamenDbContext _context;
    public ProductoRepository(ExamenDbContext dbContext)
    {
        _context = dbContext;
    }

    public async Task<List<ProductoDto>> ObtenerProductosPorPrecio(decimal precio)
    {
        var productsByPrice = await _context.Products
            .Where(x => x.Price >= precio)
            .Select(x => new ProductoDto
            {
                ProductoId = x.Productid,
                Nombre = x.Name,
                Descripcion = x.Description,
                Precio = x.Price,
            })
            .ToListAsync();

        return productsByPrice;
    }

    public async Task<ProductoDto?> ObtenerProductoMasCaro()
    {
        var getProductExpensive = await _context.Products
            .OrderByDescending(x => x.Price)
            .Select(x => new ProductoDto
            {
                ProductoId = x.Productid,
                Nombre = x.Name,
                Descripcion = x.Description,
                Precio = x.Price
            })
            .FirstOrDefaultAsync();

        return getProductExpensive;
    }

    public async Task<ProductsMeanDto> ObtenerPromedioDePrecios()
    {
        var getProduct = await _context.Products
            .Select(x => new ProductoDto
            {
                ProductoId = x.Productid,
                Nombre = x.Name,
                Descripcion = x.Description,
                Precio = x.Price
            })
            .ToListAsync();
        var promedio = _context.Products
            .Select(x => x.Price).Average();
        return new ProductsMeanDto()
        {
            Productos = getProduct,
            Promedio = promedio
        };
    }

    public decimal Average()
    {
          var data =  _context.Products.Average(x =>x.Price);
          return data;
    }

    public async Task<List<ProductoDto>> ObtenerProductosSinDescripcion()
    {
        var products = await _context.Products
            .Where(x => string.IsNullOrEmpty(x.Description))
            .Select(x => new ProductoDto
            {
                ProductoId = x.Productid,
                Nombre = x.Name,
                Descripcion = x.Description,
                Precio = x.Price
            })
            .ToListAsync();

        return products;
    }
}