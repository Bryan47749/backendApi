using AppFacturacion.Application.Common.Models;
using MediatR;

namespace AppFacturacion.Application.Features.Health.Queries;

public sealed class GetHealthPingQueryHandler : IRequestHandler<GetHealthPingQuery, Result<HealthPingDto>>
{
    public Task<Result<HealthPingDto>> Handle(GetHealthPingQuery request, CancellationToken cancellationToken)
    {
        var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

        var response = new HealthPingDto(
            Message: "pong",
            TimestampUtc: DateTimeOffset.UtcNow,
            Environment: environmentName);

        return Task.FromResult(Result<HealthPingDto>.Success(response));
    }
}
