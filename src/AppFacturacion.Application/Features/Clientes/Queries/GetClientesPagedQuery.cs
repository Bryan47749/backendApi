using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using FluentValidation;
using MediatR;

namespace AppFacturacion.Application.Features.Clientes.Queries;

public sealed record GetClientesPagedQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    bool? Estado = null) : IRequest<Result<PagedResponse<ClienteDto>>>;

public sealed class GetClientesPagedQueryValidator : AbstractValidator<GetClientesPagedQuery>
{
    public GetClientesPagedQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetClientesPagedQueryHandler : IRequestHandler<GetClientesPagedQuery, Result<PagedResponse<ClienteDto>>>
{
    private readonly IClienteRepository _clienteRepository;

    public GetClientesPagedQueryHandler(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<Result<PagedResponse<ClienteDto>>> Handle(GetClientesPagedQuery request, CancellationToken cancellationToken)
    {
        var clientes = await _clienteRepository.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.Estado,
            cancellationToken);

        return Result<PagedResponse<ClienteDto>>.Success(clientes.ToDto());
    }
}
