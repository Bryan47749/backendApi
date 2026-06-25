using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using AppFacturacion.Domain.Entities;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Clientes.Commands;

public sealed record CreateClienteCommand(
    string Cedula,
    string Nombre,
    string? Telefono,
    string? Direccion,
    string? Correo) : IRequest<Result<ClienteDto>>;

public sealed class CreateClienteCommandValidator : AbstractValidator<CreateClienteCommand>
{
    public CreateClienteCommandValidator()
    {
        RuleFor(x => x.Cedula).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Telefono).MaximumLength(15);
        RuleFor(x => x.Direccion).MaximumLength(150);
        RuleFor(x => x.Correo).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Correo));
        RuleFor(x => x.Correo).MaximumLength(100);
    }
}

public sealed class CreateClienteCommandHandler : IRequestHandler<CreateClienteCommand, Result<ClienteDto>>
{
    private readonly IClienteRepository _clienteRepository;

    public CreateClienteCommandHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<ClienteDto>> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
    {
        var existing = await _clienteRepository.GetByCedulaAsync(request.Cedula, null, cancellationToken);

        if (existing is not null)
        {
            return Result<ClienteDto>.Failure(ClienteErrors.CedulaDuplicada);
        }

        var cliente = Cliente.Create(
            request.Cedula.Trim(),
            request.Nombre.Trim(),
            request.Telefono?.Trim(),
            request.Direccion?.Trim(),
            request.Correo?.Trim().ToLowerInvariant());

        await _clienteRepository.AddAsync(cliente, cancellationToken);
        await _clienteRepository.SaveChangesAsync(cancellationToken);

        return Result<ClienteDto>.Success(cliente.ToDto());
    }
}
