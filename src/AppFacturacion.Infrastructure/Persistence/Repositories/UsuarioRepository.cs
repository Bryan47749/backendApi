using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppFacturacion.Infrastructure.Persistence.Repositories;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task AddAsync(Usuario usuario, CancellationToken cancellationToken)
        => _context.Usuarios.AddAsync(usuario, cancellationToken).AsTask();

    public Task<Usuario?> GetByIdAsync(int idUsuario, bool asNoTracking, CancellationToken cancellationToken)
    {
        var query = _context.Usuarios.AsQueryable();

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(x => x.IdUsuario == idUsuario, cancellationToken);
    }

    public Task<Usuario?> GetByCorreoAsync(string correo, int? excludeIdUsuario, CancellationToken cancellationToken)
    {
        var normalizedCorreo = correo.Trim().ToLowerInvariant();

        return _context.Usuarios.FirstOrDefaultAsync(
            x => x.Correo.ToLower() == normalizedCorreo && (!excludeIdUsuario.HasValue || x.IdUsuario != excludeIdUsuario.Value),
            cancellationToken);
    }

    public async Task<PagedResponse<Usuario>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        bool? estado,
        CancellationToken cancellationToken)
    {
        var query = _context.Usuarios.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = $"%{search.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.Nombre, searchTerm) || EF.Functions.Like(x.Correo, searchTerm));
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

        return new PagedResponse<Usuario>(items, pageNumber, pageSize, totalCount);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => _context.SaveChangesAsync(cancellationToken);
}
