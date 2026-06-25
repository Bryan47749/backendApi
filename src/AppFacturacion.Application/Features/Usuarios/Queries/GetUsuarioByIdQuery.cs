using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Usuarios.Queries;

public sealed record GetUsuarioByIdQuery(int IdUsuario) : IRequest<Result<UsuarioDto>>;

public sealed class GetUsuarioByIdQueryValidator : AbstractValidator<GetUsuarioByIdQuery>
{
    public GetUsuarioByIdQueryValidator()
    {
        RuleFor(x => x.IdUsuario).GreaterThan(0);
    }
}

public sealed class GetUsuarioByIdQueryHandler : IRequestHandler<GetUsuarioByIdQuery, Result<UsuarioDto>>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public GetUsuarioByIdQueryHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Result<UsuarioDto>> Handle(GetUsuarioByIdQuery request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(request.IdUsuario, true, cancellationToken);

        return usuario is null
            ? Result<UsuarioDto>.Failure(UsuarioErrors.NotFound)
            : Result<UsuarioDto>.Success(usuario.ToDto());
    }
}
