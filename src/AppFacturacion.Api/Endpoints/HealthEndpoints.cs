using AppFacturacion.Application.Features.Health.Queries;
using Asp.Versioning;
using MediatR;

namespace AppFacturacion.Api.Endpoints;

public static class HealthEndpoints
{
    public static RouteGroupBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        var apiVersionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(1, 0))
            .ReportApiVersions()
            .Build();

        var group = app
            .MapGroup("/api/v{version:apiVersion}/health")
            .WithApiVersionSet(apiVersionSet);

        group.MapGet("/ping", async (ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetHealthPingQuery(), cancellationToken);
                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.BadRequest(result.Error);
            })
            .MapToApiVersion(new ApiVersion(1, 0))
            .AllowAnonymous()
            .WithName("HealthPing");

        return group;
    }
}
