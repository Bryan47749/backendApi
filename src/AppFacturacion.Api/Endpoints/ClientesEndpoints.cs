using AppFacturacion.Api.Extensions;
using AppFacturacion.Application.Features.Clientes.Commands;
using AppFacturacion.Application.Features.Clientes.Queries;
using Asp.Versioning;
using MediatR;

namespace AppFacturacion.Api.Endpoints;

public static class ClientesEndpoints
{
    public static RouteGroupBuilder MapClientesEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1, 0))
            .ReportApiVersions()
            .Build();

        var group = app
            .MapGroup("/api/v{version:apiVersion}/clientes")
            .WithApiVersionSet(apiVersionSet)
            .MapToApiVersion(new ApiVersion(1, 0));

        group.MapPost(string.Empty, async (CreateClienteCommand command, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(command, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("CreateCliente");

        group.MapGet("/{id:int}", async (int id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetClienteByIdQuery(id), cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("GetClienteById");

        group.MapGet(string.Empty, async (
            int? pageNumber,
            int? pageSize,
                string? search,
                bool? estado,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
            var query = new GetClientesPagedQuery(pageNumber ?? 1, pageSize ?? 10, search, estado);
                var result = await sender.Send(query, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("GetClientesPaged");

        group.MapPut("/{id:int}", async (int id, UpdateClienteRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new UpdateClienteCommand(
                    id,
                    request.Cedula,
                    request.Nombre,
                    request.Telefono,
                    request.Direccion,
                    request.Correo,
                    request.Estado);

                var result = await sender.Send(command, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("UpdateCliente");

        group.MapDelete("/{id:int}", async (int id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new DeleteClienteCommand(id), cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("DeleteCliente");

        return group;
    }

    public sealed record UpdateClienteRequest(
        string Cedula,
        string Nombre,
        string? Telefono,
        string? Direccion,
        string? Correo,
        bool Estado);
}
