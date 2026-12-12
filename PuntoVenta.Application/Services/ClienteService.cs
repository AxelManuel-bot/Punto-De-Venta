using PuntoVenta.Application.Exceptions;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces;
namespace PuntoVenta.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repo;
    private readonly IUnitOfWork _uow;
    public ClienteService(IClienteRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }
    public async Task<List<ClienteViewModel>> ListarAsync() =>
        (await _repo.ListarAsync()).OrderBy(c => c.Nombre).Select(ToVm).ToList();
    public async Task<ClienteViewModel?> ObtenerAsync(int id)
    {
        var c = await _repo.ObtenerPorIdAsync(id);
        return c is null ? null : ToVm(c);
    }
    public async Task CrearAsync(ClienteViewModel vm)
    {
        var c = new Cliente();
        Copiar(vm, c);
        await _repo.AgregarAsync(c);
        await _uow.GuardarCambiosAsync();
    }
    public async Task EditarAsync(ClienteViewModel vm)
    {
        var c = await _repo.ObtenerPorIdAsync(vm.Id)
            ?? throw new NegocioException("El cliente no existe.");
        Copiar(vm, c);
        await _uow.GuardarCambiosAsync();
    }
    public async Task EliminarAsync(int id)
    {
        var c = await _repo.ObtenerPorIdAsync(id)
            ?? throw new NegocioException("El cliente no existe.");
        if (await _repo.TieneVentasAsync(id))
            throw new NegocioException(
                $"No se puede eliminar a '{c.Nombre}' porque tiene ventas registradas.");
        _repo.Eliminar(c);
        await _uow.GuardarCambiosAsync();
    }
    // Pasa los datos del ViewModel a la entidad (limpiando espacios sobrantes)
    private static void Copiar(ClienteViewModel vm, Cliente c)
    {
        c.Nombre = vm.Nombre.Trim();
        c.Documento = vm.Documento?.Trim()?? string.Empty;
        c.Telefono = vm.Telefono?.Trim();
        c.Email = vm.Email?.Trim();
        c.Direccion = vm.Direccion?.Trim();
    }
    // Pasa los datos de la entidad al ViewModel
    private static ClienteViewModel ToVm(Cliente c) => new()
    {
        Id = c.Id, Nombre = c.Nombre,Documento = c.Documento, Telefono = c.Telefono, Email = c.Email, Direccion = c.Direccion
    };
}