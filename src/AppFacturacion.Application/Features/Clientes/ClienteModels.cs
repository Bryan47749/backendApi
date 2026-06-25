using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;

namespace AppFacturacion.Application.Features.Clientes;

public sealed record ClienteDto(
    int IdCliente,
    string Cedula,
    string Nombre,
    string? Telefono,
    string? Direccion,
    string? Correo,
    bool Estado,
    DateTime FechaCreacion);

public static class ClienteMappings
{
    public static ClienteDto ToDto(this Cliente cliente)
        => new(
            cliente.IdCliente,
            cliente.Cedula,
            cliente.Nombre,
            cliente.Telefono,
            cliente.Direccion,
            cliente.Correo,
            cliente.Estado,
            cliente.FechaCreacion);

    public static PagedResponse<ClienteDto> ToDto(this PagedResponse<Cliente> paged)
        => new(
            paged.Items.Select(item => item.ToDto()).ToArray(),
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
}

public static class ClienteErrors
{
    public static readonly Error NotFound = new("Cliente.NotFound", "Cliente no encontrado.");
    public static readonly Error CedulaDuplicada = new("Cliente.CedulaDuplicada", "La cédula ya existe.");
}
