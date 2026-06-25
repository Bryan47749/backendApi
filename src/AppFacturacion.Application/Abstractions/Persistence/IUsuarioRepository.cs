using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;

namespace AppFacturacion.Application.Abstractions.Persistence;

public interface IUsuarioRepository
{
    Task AddAsync(Usuario usuario, CancellationToken cancellationToken);

    Task<Usuario?> GetByIdAsync(int idUsuario, bool asNoTracking, CancellationToken cancellationToken);

    Task<Usuario?> GetByCorreoAsync(string correo, int? excludeIdUsuario, CancellationToken cancellationToken);

    Task<PagedResponse<Usuario>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        bool? estado,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
