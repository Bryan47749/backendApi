namespace AppFacturacion.Application.Features.Health.Queries;

public sealed record HealthPingDto(string Message, DateTimeOffset TimestampUtc, string Environment);
