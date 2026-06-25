using System.Net;
using System.Net.Http.Json;
using AppFacturacion.Application.Features.Clientes;
using AppFacturacion.Application.Features.Clientes.Commands;

namespace AppFacturacion.IntegrationTests.Clientes;

[Collection("Integration")]
public sealed class ClientesEndpointsTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CreateClienteCommand ValidCreateCommand(string cedula = "0102030405") =>
        new(cedula, "Carlos Pérez", "0991234567", "Av. Principal 123", "carlos@correo.com");

    // ─── POST /api/v1/clientes ───────────────────────────────────────────────

    [Fact]
    public async Task Post_ComandoValido_DeberiaRetornar200ConDto()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/clientes", ValidCreateCommand("1111111111"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<ClienteDto>();
        Assert.NotNull(dto);
        Assert.Equal("1111111111", dto.Cedula);
        Assert.Equal("Carlos Pérez", dto.Nombre);
        Assert.True(dto.Estado);
    }

    [Fact]
    public async Task Post_CedulaDuplicada_DeberiaRetornar409Conflict()
    {
        await _client.PostAsJsonAsync("/api/v1/clientes", ValidCreateCommand("2222222222"));

        var response = await _client.PostAsJsonAsync("/api/v1/clientes", ValidCreateCommand("2222222222"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_ComandoInvalido_DeberiaRetornar400BadRequest()
    {
        var command = new CreateClienteCommand("", "", null, null, "no-es-email");

        var response = await _client.PostAsJsonAsync("/api/v1/clientes", command);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ─── GET /api/v1/clientes/{id} ───────────────────────────────────────────

    [Fact]
    public async Task GetById_ClienteExistente_DeberiaRetornar200ConDto()
    {
        var created = await _client.PostAsJsonAsync("/api/v1/clientes", ValidCreateCommand("3333333333"));
        var createdDto = await created.Content.ReadFromJsonAsync<ClienteDto>();

        var response = await _client.GetAsync($"/api/v1/clientes/{createdDto!.IdCliente}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<ClienteDto>();
        Assert.Equal(createdDto.IdCliente, dto!.IdCliente);
        Assert.Equal("3333333333", dto.Cedula);
    }

    [Fact]
    public async Task GetById_ClienteInexistente_DeberiaRetornar404NotFound()
    {
        var response = await _client.GetAsync("/api/v1/clientes/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ─── GET /api/v1/clientes (paginado) ─────────────────────────────────────

    [Fact]
    public async Task GetPaged_DeberiaRetornar200ConListaPaginada()
    {
        await _client.PostAsJsonAsync("/api/v1/clientes", ValidCreateCommand("4444444444"));

        var response = await _client.GetAsync("/api/v1/clientes?pageNumber=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ─── PUT /api/v1/clientes/{id} ───────────────────────────────────────────

    [Fact]
    public async Task Put_ClienteExistente_DeberiaRetornar200Actualizado()
    {
        var created = await _client.PostAsJsonAsync("/api/v1/clientes", ValidCreateCommand("5555555555"));
        var createdDto = await created.Content.ReadFromJsonAsync<ClienteDto>();

        var updateBody = new { Cedula = "5555555555", Nombre = "Nombre Actualizado", Telefono = (string?)null, Direccion = (string?)null, Correo = (string?)null, Estado = true };
        var response = await _client.PutAsJsonAsync($"/api/v1/clientes/{createdDto!.IdCliente}", updateBody);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<ClienteDto>();
        Assert.Equal("Nombre Actualizado", dto!.Nombre);
    }

    // ─── DELETE /api/v1/clientes/{id} (soft delete) ──────────────────────────

    [Fact]
    public async Task Delete_ClienteExistente_DeberiaRetornar204YDesactivarloLogicamente()
    {
        var created = await _client.PostAsJsonAsync("/api/v1/clientes", ValidCreateCommand("6666666666"));
        var createdDto = await created.Content.ReadFromJsonAsync<ClienteDto>();

        var deleteResponse = await _client.DeleteAsync($"/api/v1/clientes/{createdDto!.IdCliente}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/v1/clientes/{createdDto.IdCliente}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var dto = await getResponse.Content.ReadFromJsonAsync<ClienteDto>();
        Assert.False(dto!.Estado);
    }

    [Fact]
    public async Task Delete_ClienteInexistente_DeberiaRetornar404()
    {
        var response = await _client.DeleteAsync("/api/v1/clientes/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
