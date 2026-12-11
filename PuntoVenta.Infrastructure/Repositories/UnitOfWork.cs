using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PuntoVenta.Application.Exceptions;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaccion;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> GuardarCambiosAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task<T> EjecutarEnTransaccionSerializableAsync<T>(Func<Task<T>> operacion)
    {
        const string mensaje = "Otra operación se guardó al mismo tiempo. Revisa el stock y vuelve a confirmar la venta.";
        try
        {
            await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var resultado = await operacion();
            await transaccion.CommitAsync();
            return resultado;
        }
        catch (SqlException ex) when (ex.Number is 1205 or 2601 or 2627)
        {
            throw new NegocioException(mensaje);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 1205 or 2601 or 2627 })
        {
            throw new NegocioException(mensaje);
        }
    }

    public async Task IniciarTransaccionAsync()
    {
        _transaccion = await _context.Database.BeginTransactionAsync();
    }

    public async Task ConfirmarTransaccionAsync()
    {
        if (_transaccion != null)
        {
            await _transaccion.CommitAsync();
            await _transaccion.DisposeAsync();
            _transaccion = null;
        }
    }

    public async Task RevertirTransaccionAsync()
    {
        if (_transaccion != null)
        {
            await _transaccion.RollbackAsync();
            await _transaccion.DisposeAsync();
            _transaccion = null;
        }
    }
}