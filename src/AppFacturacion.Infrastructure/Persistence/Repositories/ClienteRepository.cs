using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppFacturacion.Infrastructure.Persistence.Repositories;

public sealed class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task AddAsync(Cliente cliente, CancellationToken cancellationToken)
        => _context.Clientes.AddAsync(cliente, cancellationToken).AsTask();

    public Task<Cliente?> GetByIdAsync(int idCliente, bool asNoTracking, CancellationToken cancellationToken)
    {
        var query = _context.Clientes.AsQueryable();

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(x => x.IdCliente == idCliente, cancellationToken);
    }

    public Task<Cliente?> GetByCedulaAsync(string cedula, int? excludeIdCliente, CancellationToken cancellationToken)
    {
        var normalizedCedula = cedula.Trim();

        return _context.Clientes.FirstOrDefaultAsync(
            x => x.Cedula == normalizedCedula && (!excludeIdCliente.HasValue || x.IdCliente != excludeIdCliente.Value),
            cancellationToken);
    }

    public async Task<PagedResponse<Cliente>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        bool? estado,
        CancellationToken cancellationToken)
    {
        var query = _context.Clientes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = $"%{search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.Nombre, searchTerm) || EF.Functions.Like(x.Cedula, searchTerm));
        }

        if (estado.HasValue)
        {
            query = query.Where(x => x.Estado == estado.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.FechaCreacion)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(cancellationToken);

        return new PagedResponse<Cliente>(items, pageNumber, pageSize, totalCount);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => _context.SaveChangesAsync(cancellationToken);
}
