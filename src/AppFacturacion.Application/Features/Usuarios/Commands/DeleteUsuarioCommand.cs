using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Usuarios.Commands;

public sealed record DeleteUsuarioCommand(int IdUsuario) : IRequest<Result>;

public sealed class DeleteUsuarioCommandValidator : AbstractValidator<DeleteUsuarioCommand>
{
    public DeleteUsuarioCommandValidator()
    {
        RuleFor(x => x.IdUsuario).GreaterThan(0);
    }
}

public sealed class DeleteUsuarioCommandHandler : IRequestHandler<DeleteUsuarioCommand, Result>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public DeleteUsuarioCommandHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Result> Handle(DeleteUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(request.IdUsuario, false, cancellationToken);

        if (usuario is null)
        {
            return Result.Failure(UsuarioErrors.NotFound);
        }

        usuario.SoftDelete();
        await _usuarioRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
