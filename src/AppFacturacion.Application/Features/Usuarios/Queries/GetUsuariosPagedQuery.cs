using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Usuarios.Queries;

public sealed record GetUsuariosPagedQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    bool? Estado = null) : IRequest<Result<PagedResponse<UsuarioDto>>>;

public sealed class GetUsuariosPagedQueryValidator : AbstractValidator<GetUsuariosPagedQuery>
{
    public GetUsuariosPagedQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetUsuariosPagedQueryHandler : IRequestHandler<GetUsuariosPagedQuery, Result<PagedResponse<UsuarioDto>>>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public GetUsuariosPagedQueryHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Result<PagedResponse<UsuarioDto>>> Handle(GetUsuariosPagedQuery request, CancellationToken cancellationToken)
    {
        var usuarios = await _usuarioRepository.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.Estado,
            cancellationToken);

        return Result<PagedResponse<UsuarioDto>>.Success(usuarios.ToDto());
    }
}
