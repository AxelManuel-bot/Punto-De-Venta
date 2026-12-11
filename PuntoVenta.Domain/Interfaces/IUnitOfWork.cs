namespace PuntoVenta.Domain.Interfaces;

public interface IUnitOfWork
{
    Task<int> GuardarCambiosAsync();
    Task<T> EjecutarEnTransaccionSerializableAsync<T>(Func<Task<T>> operacion);
    Task IniciarTransaccionAsync();
    Task ConfirmarTransaccionAsync();
    Task RevertirTransaccionAsync();
}