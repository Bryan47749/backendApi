using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;

namespace AppFacturacion.Application.Abstractions.Persistence;

public interface IClienteRepository
{
    Task AddAsync(Cliente cliente, CancellationToken cancellationToken);

    Task<Cliente?> GetByIdAsync(int idCliente, bool asNoTracking, CancellationToken cancellationToken);

    Task<Cliente?> GetByCedulaAsync(string cedula, int? excludeIdCliente, CancellationToken cancellationToken);

    Task<PagedResponse<Cliente>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        bool? estado,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
