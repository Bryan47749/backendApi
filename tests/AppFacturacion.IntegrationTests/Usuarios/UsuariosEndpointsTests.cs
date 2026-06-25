using System.Net;
using System.Net.Http.Json;
using AppFacturacion.Application.Features.Usuarios;
using AppFacturacion.Application.Features.Usuarios.Commands;

namespace AppFacturacion.IntegrationTests.Usuarios;

[Collection("Integration")]
public sealed class UsuariosEndpointsTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static CreateUsuarioCommand ValidCreateCommand(string correo = "test@test.com") =>
        new("Ana García", correo, "Password123!", "Administrador");

    // ─── POST /api/v1/usuarios ───────────────────────────────────────────────

    [Fact]
    public async Task Post_ComandoValido_DeberiaRetornar200ConDto()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/usuarios", ValidCreateCommand("post1@test.com"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.NotNull(dto);
        Assert.Equal("Ana García", dto.Nombre);
        Assert.Equal("post1@test.com", dto.Correo);
        Assert.Equal("Administrador", dto.Rol);
        Assert.True(dto.Estado);
    }

    [Fact]
    public async Task Post_CorreoDuplicado_DeberiaRetornar409Conflict()
    {
        await _client.PostAsJsonAsync("/api/v1/usuarios", ValidCreateCommand("dup@test.com"));

        var response = await _client.PostAsJsonAsync("/api/v1/usuarios", ValidCreateCommand("dup@test.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_ComandoInvalido_DeberiaRetornar400BadRequest()
    {
        var command = new CreateUsuarioCommand("", "no-email", "corto", "RolInvalido");

        var response = await _client.PostAsJsonAsync("/api/v1/usuarios", command);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ─── GET /api/v1/usuarios/{id} ───────────────────────────────────────────

    [Fact]
    public async Task GetById_UsuarioExistente_DeberiaRetornar200ConDto()
    {
        var created = await _client.PostAsJsonAsync("/api/v1/usuarios", ValidCreateCommand("getbyid@test.com"));
        var createdDto = await created.Content.ReadFromJsonAsync<UsuarioDto>();

        var response = await _client.GetAsync($"/api/v1/usuarios/{createdDto!.IdUsuario}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.Equal(createdDto.IdUsuario, dto!.IdUsuario);
        Assert.Equal("getbyid@test.com", dto.Correo);
    }

    [Fact]
    public async Task GetById_UsuarioInexistente_DeberiaRetornar404NotFound()
    {
        var response = await _client.GetAsync("/api/v1/usuarios/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ─── GET /api/v1/usuarios (paginado) ─────────────────────────────────────

    [Fact]
    public async Task GetPaged_DeberiaRetornar200ConListaPaginada()
    {
        await _client.PostAsJsonAsync("/api/v1/usuarios", ValidCreateCommand("paged1@test.com"));

        var response = await _client.GetAsync("/api/v1/usuarios?pageNumber=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ─── PUT /api/v1/usuarios/{id} ───────────────────────────────────────────

    [Fact]
    public async Task Put_UsuarioExistente_DeberiaRetornar200Actualizado()
    {
        var created = await _client.PostAsJsonAsync("/api/v1/usuarios", ValidCreateCommand("update@test.com"));
        var createdDto = await created.Content.ReadFromJsonAsync<UsuarioDto>();

        var updateBody = new { Nombre = "Nombre Actualizado", Correo = "update@test.com", Password = (string?)null, Rol = "Facturador", Estado = true };
        var response = await _client.PutAsJsonAsync($"/api/v1/usuarios/{createdDto!.IdUsuario}", updateBody);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.Equal("Nombre Actualizado", dto!.Nombre);
        Assert.Equal("Facturador", dto.Rol);
    }

    // ─── DELETE /api/v1/usuarios/{id} (soft delete) ──────────────────────────

    [Fact]
    public async Task Delete_UsuarioExistente_DeberiaRetornar204YDesactivarloLogicamente()
    {
        var created = await _client.PostAsJsonAsync("/api/v1/usuarios", ValidCreateCommand("delete@test.com"));
        var createdDto = await created.Content.ReadFromJsonAsync<UsuarioDto>();

        var deleteResponse = await _client.DeleteAsync($"/api/v1/usuarios/{createdDto!.IdUsuario}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // El registro sigue existiendo pero con Estado = false
        var getResponse = await _client.GetAsync($"/api/v1/usuarios/{createdDto.IdUsuario}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var dto = await getResponse.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.False(dto!.Estado);
    }

    [Fact]
    public async Task Delete_UsuarioInexistente_DeberiaRetornar404()
    {
        var response = await _client.DeleteAsync("/api/v1/usuarios/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
