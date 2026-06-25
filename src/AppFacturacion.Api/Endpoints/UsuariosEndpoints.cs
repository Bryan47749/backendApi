using AppFacturacion.Api.Extensions;
using AppFacturacion.Application.Features.Usuarios.Commands;
using AppFacturacion.Application.Features.Usuarios.Queries;
using Asp.Versioning;
using MediatR;

namespace AppFacturacion.Api.Endpoints;

public static class UsuariosEndpoints
{
    public static RouteGroupBuilder MapUsuariosEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1, 0))
            .ReportApiVersions()
            .Build();

        var group = app
            .MapGroup("/api/v{version:apiVersion}/usuarios")
            .WithApiVersionSet(apiVersionSet)
            .MapToApiVersion(new ApiVersion(1, 0));

        group.MapPost(string.Empty, async (CreateUsuarioCommand command, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(command, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("CreateUsuario");

        group.MapGet("/{id:int}", async (int id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetUsuarioByIdQuery(id), cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("GetUsuarioById");

        group.MapGet(string.Empty, async (
            int? pageNumber,
            int? pageSize,
                string? search,
                bool? estado,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
            var query = new GetUsuariosPagedQuery(pageNumber ?? 1, pageSize ?? 10, search, estado);
                var result = await sender.Send(query, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("GetUsuariosPaged");

        group.MapPut("/{id:int}", async (int id, UpdateUsuarioRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new UpdateUsuarioCommand(
                    id,
                    request.Nombre,
                    request.Correo,
                    request.Password,
                    request.Rol,
                    request.Estado);

                var result = await sender.Send(command, cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("UpdateUsuario");

        group.MapDelete("/{id:int}", async (int id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new DeleteUsuarioCommand(id), cancellationToken);
                return result.ToHttpResult();
            })
            .WithName("DeleteUsuario");

        return group;
    }

    public sealed record UpdateUsuarioRequest(
        string Nombre,
        string Correo,
        string? Password,
        string Rol,
        bool Estado);
}
