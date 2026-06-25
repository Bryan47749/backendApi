using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Clientes.Queries;

public sealed record GetClienteByIdQuery(int IdCliente) : IRequest<Result<ClienteDto>>;

public sealed class GetClienteByIdQueryValidator : AbstractValidator<GetClienteByIdQuery>
{
    public GetClienteByIdQueryValidator()
    {
        RuleFor(x => x.IdCliente).GreaterThan(0);
    }
}

public sealed class GetClienteByIdQueryHandler : IRequestHandler<GetClienteByIdQuery, Result<ClienteDto>>
{
    private readonly IClienteRepository _clienteRepository;

    public GetClienteByIdQueryHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<ClienteDto>> Handle(GetClienteByIdQuery request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.GetByIdAsync(request.IdCliente, true, cancellationToken);

        return cliente is null
            ? Result<ClienteDto>.Failure(ClienteErrors.NotFound)
            : Result<ClienteDto>.Success(cliente.ToDto());
    }
}
