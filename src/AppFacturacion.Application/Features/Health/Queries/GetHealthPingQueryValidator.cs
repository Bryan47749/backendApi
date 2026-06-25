using FluentValidation;

namespace AppFacturacion.Application.Features.Health.Queries;

public sealed class GetHealthPingQueryValidator : AbstractValidator<GetHealthPingQuery>
{
    public GetHealthPingQueryValidator()
    {
        RuleFor(x => x).NotNull();
    }
}
