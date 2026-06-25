namespace AppFacturacion.Infrastructure.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "AppFacturacion";

    public string Audience { get; init; } = "AppFacturacion.Client";

    public string SecretKey { get; init; } = "CHANGE_THIS_IN_PRODUCTION_WITH_AT_LEAST_32_CHARS";

    public int AccessTokenMinutes { get; init; } = 30;
}
