using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Clientes.Commands;

public sealed record UpdateClienteCommand(
    int IdCliente,
    string Cedula,
    string Nombre,
    string? Telefono,
    string? Direccion,
    string? Correo,
    bool Estado) : IRequest<Result<ClienteDto>>;

public sealed class UpdateClienteCommandValidator : AbstractValidator<UpdateClienteCommand>
{
    public UpdateClienteCommandValidator()
    {
        RuleFor(x => x.IdCliente).GreaterThan(0);
        RuleFor(x => x.Cedula).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Telefono).MaximumLength(15);
        RuleFor(x => x.Direccion).MaximumLength(150);
        RuleFor(x => x.Correo).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Correo));
        RuleFor(x => x.Correo).MaximumLength(100);
    }
}

public sealed class UpdateClienteCommandHandler : IRequestHandler<UpdateClienteCommand, Result<ClienteDto>>
{
    private readonly IClienteRepository _clienteRepository;

    public UpdateClienteCommandHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<ClienteDto>> Handle(UpdateClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.GetByIdAsync(request.IdCliente, false, cancellationToken);

        if (cliente is null)
        {
            return Result<ClienteDto>.Failure(ClienteErrors.NotFound);
        }

        var duplicatedCedula = await _clienteRepository.GetByCedulaAsync(request.Cedula, request.IdCliente, cancellationToken);
        if (duplicatedCedula is not null)
        {
            return Result<ClienteDto>.Failure(ClienteErrors.CedulaDuplicada);
        }

        cliente.Update(
            request.Cedula.Trim(),
            request.Nombre.Trim(),
            request.Telefono?.Trim(),
            request.Direccion?.Trim(),
            request.Correo?.Trim().ToLowerInvariant(),
            request.Estado);

        await _clienteRepository.SaveChangesAsync(cancellationToken);

        return Result<ClienteDto>.Success(cliente.ToDto());
    }
}
