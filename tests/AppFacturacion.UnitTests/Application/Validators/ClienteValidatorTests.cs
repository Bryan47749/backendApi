using AppFacturacion.Application.Features.Clientes.Commands;
using AppFacturacion.Application.Features.Clientes.Queries;

namespace AppFacturacion.UnitTests.Application.Validators;

public sealed class ClienteValidatorTests
{
    // ─── CreateClienteCommand ────────────────────────────────────────────────

    private static CreateClienteCommand ValidCreateCommand() =>
        new("0102030405", "Carlos Pérez", "0991234567", "Av. Principal 123", "carlos@correo.com");

    [Fact]
    public async Task CreateValidator_ComandoValido_DeberiaSerValido()
    {
        var validator = new CreateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand());
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_CedulaVacia_DeberiaFallar()
    {
        var validator = new CreateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand() with { Cedula = "" });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_NombreVacio_DeberiaFallar()
    {
        var validator = new CreateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand() with { Nombre = "" });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_CorreoInvalido_DeberiaFallar()
    {
        var validator = new CreateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand() with { Correo = "no-es-email" });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_CorreoNulo_DeberiaSerValido()
    {
        var validator = new CreateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand() with { Correo = null });
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_TelefonoMasDe15Chars_DeberiaFallar()
    {
        var validator = new CreateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand() with { Telefono = new string('1', 16) });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_DireccionMasDe150Chars_DeberiaFallar()
    {
        var validator = new CreateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand() with { Direccion = new string('A', 151) });
        Assert.False(result.IsValid);
    }

    // ─── UpdateClienteCommand ────────────────────────────────────────────────

    private static UpdateClienteCommand ValidUpdateCommand() =>
        new(1, "0102030405", "Carlos Pérez", null, null, null, true);

    [Fact]
    public async Task UpdateValidator_ComandoValido_DeberiaSerValido()
    {
        var validator = new UpdateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidUpdateCommand());
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UpdateValidator_IdEnCero_DeberiaFallar()
    {
        var validator = new UpdateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidUpdateCommand() with { IdCliente = 0 });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task UpdateValidator_CorreoInvalidoPresente_DeberiaFallar()
    {
        var validator = new UpdateClienteCommandValidator();
        var result = await validator.ValidateAsync(ValidUpdateCommand() with { Correo = "no-es-email" });
        Assert.False(result.IsValid);
    }

    // ─── DeleteClienteCommand ────────────────────────────────────────────────

    [Fact]
    public async Task DeleteValidator_IdValido_DeberiaSerValido()
    {
        var validator = new DeleteClienteCommandValidator();
        var result = await validator.ValidateAsync(new DeleteClienteCommand(1));
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task DeleteValidator_IdInvalido_DeberiaFallar(int id)
    {
        var validator = new DeleteClienteCommandValidator();
        var result = await validator.ValidateAsync(new DeleteClienteCommand(id));
        Assert.False(result.IsValid);
    }

    // ─── GetClienteByIdQuery ─────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdValidator_IdValido_DeberiaSerValido()
    {
        var validator = new GetClienteByIdQueryValidator();
        var result = await validator.ValidateAsync(new GetClienteByIdQuery(10));
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task GetByIdValidator_IdCero_DeberiaFallar()
    {
        var validator = new GetClienteByIdQueryValidator();
        var result = await validator.ValidateAsync(new GetClienteByIdQuery(0));
        Assert.False(result.IsValid);
    }
}
