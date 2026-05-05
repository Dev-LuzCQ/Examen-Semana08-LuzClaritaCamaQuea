namespace Examen_Semena08_LuzCamaQuea.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;

    IClienteRepository Clientes { get; }
    IProductoRepository Productos { get; }
    IOrderRepository Orders { get; }

    int SaveChanges();
    Task<int> SaveChangesAsync();

}