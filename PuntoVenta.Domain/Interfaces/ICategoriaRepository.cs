using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces;

public interface ICategoriaRepository : IRepository<Categoria>
{
  
    Task<bool> TieneProductosAsync(int categoriaId);

}