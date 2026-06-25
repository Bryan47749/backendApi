using AppFacturacion.Application.Common.Models;
using MediatR;

namespace AppFacturacion.Application.Features.Health.Queries;

public sealed record GetHealthPingQuery : IRequest<Result<HealthPingDto>>;
