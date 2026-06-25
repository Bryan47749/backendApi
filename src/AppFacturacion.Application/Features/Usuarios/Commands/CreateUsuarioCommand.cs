using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Abstractions.Security;
using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Usuarios.Commands;

public sealed record CreateUsuarioCommand(
    string Nombre,
    string Correo,
    string Password,
    string Rol) : IRequest<Result<UsuarioDto>>;

public sealed class CreateUsuarioCommandValidator : AbstractValidator<CreateUsuarioCommand>
{
    public CreateUsuarioCommandValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Correo).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
        RuleFor(x => x.Rol)
            .NotEmpty()
            .Must(rol => rol is "Administrador" or "Facturador" or "Bodeguero")
            .WithMessage("El rol debe ser Administrador, Facturador o Bodeguero.");
    }
}

public sealed class CreateUsuarioCommandHandler : IRequestHandler<CreateUsuarioCommand, Result<UsuarioDto>>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUsuarioCommandHandler(IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UsuarioDto>> Handle(CreateUsuarioCommand request, CancellationToken cancellationToken)
    {
        var existing = await _usuarioRepository.GetByCorreoAsync(request.Correo, null, cancellationToken);

        if (existing is not null)
        {
            return Result<UsuarioDto>.Failure(UsuarioErrors.CorreoDuplicado);
        }

        var usuario = Usuario.Create(
            request.Nombre.Trim(),
            request.Correo.Trim().ToLowerInvariant(),
            _passwordHasher.Hash(request.Password),
            request.Rol.Trim());

        await _usuarioRepository.AddAsync(usuario, cancellationToken);
        await _usuarioRepository.SaveChangesAsync(cancellationToken);

        return Result<UsuarioDto>.Success(usuario.ToDto());
    }
}
