using AppFacturacion.Application.Features.Health.Queries;

namespace AppFacturacion.UnitTests;

public sealed class GetHealthPingQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnSuccessWithPong()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");
        var handler = new GetHealthPingQueryHandler();

        var result = await handler.Handle(new GetHealthPingQuery(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("pong", result.Value.Message);
        Assert.Equal("Development", result.Value.Environment);
    }
}
