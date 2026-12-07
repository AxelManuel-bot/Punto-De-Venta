namespace PuntoVenta.Domain.Interfaces;

public interface IUnitOfWork
{
    Task<int> GuardarCambiosAsync();
    Task IniciarTransaccionAsync();
    Task ConfirmarTransaccionAsync();
    Task RevertirTransaccionAsync();
}