using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Abstractions.Security;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Usuarios.Commands;

public sealed record UpdateUsuarioCommand(
    int IdUsuario,
    string Nombre,
    string Correo,
    string? Password,
    string Rol,
    bool Estado) : IRequest<Result<UsuarioDto>>;

public sealed class UpdateUsuarioCommandValidator : AbstractValidator<UpdateUsuarioCommand>
{
    public UpdateUsuarioCommandValidator()
    {
        RuleFor(x => x.IdUsuario).GreaterThan(0);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Correo).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(x => x.Password)
            .MinimumLength(8)
            .When(x => !string.IsNullOrWhiteSpace(x.Password));
        RuleFor(x => x.Rol)
            .NotEmpty()
            .Must(rol => rol is "Administrador" or "Facturador" or "Bodeguero")
            .WithMessage("El rol debe ser Administrador, Facturador o Bodeguero.");
    }
}

public sealed class UpdateUsuarioCommandHandler : IRequestHandler<UpdateUsuarioCommand, Result<UsuarioDto>>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UpdateUsuarioCommandHandler(IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UsuarioDto>> Handle(UpdateUsuarioCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(request.IdUsuario, false, cancellationToken);

        if (usuario is null)
        {
            return Result<UsuarioDto>.Failure(UsuarioErrors.NotFound);
        }

        var duplicatedCorreo = await _usuarioRepository.GetByCorreoAsync(request.Correo, request.IdUsuario, cancellationToken);
        if (duplicatedCorreo is not null)
        {
            return Result<UsuarioDto>.Failure(UsuarioErrors.CorreoDuplicado);
        }

        var passwordHash = string.IsNullOrWhiteSpace(request.Password)
            ? null
            : _passwordHasher.Hash(request.Password);

        usuario.Update(
            request.Nombre.Trim(),
            request.Correo.Trim().ToLowerInvariant(),
            passwordHash,
            request.Rol.Trim(),
            request.Estado);

        await _usuarioRepository.SaveChangesAsync(cancellationToken);

        return Result<UsuarioDto>.Success(usuario.ToDto());
    }
}
