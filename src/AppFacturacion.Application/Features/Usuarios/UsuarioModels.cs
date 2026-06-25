using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;

namespace AppFacturacion.Application.Features.Usuarios;

public sealed record UsuarioDto(
    int IdUsuario,
    string Nombre,
    string Correo,
    string Rol,
    bool Estado,
    DateTime FechaCreacion);

public static class UsuarioMappings
{
    public static UsuarioDto ToDto(this Usuario usuario)
        => new(
            usuario.IdUsuario,
            usuario.Nombre,
            usuario.Correo,
            usuario.Rol,
            usuario.Estado,
            usuario.FechaCreacion);

    public static PagedResponse<UsuarioDto> ToDto(this PagedResponse<Usuario> paged)
        => new(
            paged.Items.Select(item => item.ToDto()).ToArray(),
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
}

public static class UsuarioErrors
{
    public static readonly Error NotFound = new("Usuario.NotFound", "Usuario no encontrado.");
    public static readonly Error CorreoDuplicado = new("Usuario.CorreoDuplicado", "El correo ya existe.");
}
