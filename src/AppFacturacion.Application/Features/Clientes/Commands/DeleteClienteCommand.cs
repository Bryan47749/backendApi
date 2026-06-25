using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Clientes.Commands;

public sealed record DeleteClienteCommand(int IdCliente) : IRequest<Result>;

public sealed class DeleteClienteCommandValidator : AbstractValidator<DeleteClienteCommand>
{
    public DeleteClienteCommandValidator()
    {
        RuleFor(x => x.IdCliente).GreaterThan(0);
    }
}

public sealed class DeleteClienteCommandHandler : IRequestHandler<DeleteClienteCommand, Result>
{
    private readonly IClienteRepository _clienteRepository;

    public DeleteClienteCommandHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result> Handle(DeleteClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.GetByIdAsync(request.IdCliente, false, cancellationToken);

        if (cliente is null)
        {
            return Result.Failure(ClienteErrors.NotFound);
        }

        cliente.SoftDelete();
        await _clienteRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
