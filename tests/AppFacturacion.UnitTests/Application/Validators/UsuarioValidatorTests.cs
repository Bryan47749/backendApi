using AppFacturacion.Application.Features.Usuarios.Commands;
using AppFacturacion.Application.Features.Usuarios.Queries;

namespace AppFacturacion.UnitTests.Application.Validators;

public sealed class UsuarioValidatorTests
{
    // ─── CreateUsuarioCommand ────────────────────────────────────────────────

    private static CreateUsuarioCommand ValidCreateCommand() =>
        new("Ana García", "ana@empresa.com", "Password123!", "Administrador");

    [Fact]
    public async Task CreateValidator_ComandoValido_DeberiaSerValido()
    {
        var validator = new CreateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand());
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("", "ana@empresa.com", "Password123!", "Administrador")]
    [InlineData("Ana García", "", "Password123!", "Administrador")]
    [InlineData("Ana García", "no-es-email", "Password123!", "Administrador")]
    [InlineData("Ana García", "ana@empresa.com", "corta", "Administrador")]
    [InlineData("Ana García", "ana@empresa.com", "Password123!", "RolInvalido")]
    [InlineData("Ana García", "ana@empresa.com", "Password123!", "")]
    public async Task CreateValidator_DatosInvalidos_DeberiaFallar(
        string nombre, string correo, string password, string rol)
    {
        var validator = new CreateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(new CreateUsuarioCommand(nombre, correo, password, rol));
        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("Administrador")]
    [InlineData("Facturador")]
    [InlineData("Bodeguero")]
    public async Task CreateValidator_RolesValidos_DeberianSerAceptados(string rol)
    {
        var validator = new CreateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(
            new CreateUsuarioCommand("Ana", "ana@empresa.com", "Password123!", rol));
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_NombreMasDe100Chars_DeberiaFallar()
    {
        var validator = new CreateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(
            ValidCreateCommand() with { Nombre = new string('A', 101) });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task CreateValidator_PasswordMenos8Chars_DeberiaFallar()
    {
        var validator = new CreateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(ValidCreateCommand() with { Password = "Ab1234" });
        Assert.False(result.IsValid);
    }

    // ─── UpdateUsuarioCommand ────────────────────────────────────────────────

    private static UpdateUsuarioCommand ValidUpdateCommand() =>
        new(1, "Ana García", "ana@empresa.com", null, "Administrador", true);

    [Fact]
    public async Task UpdateValidator_ComandoValido_DeberiaSerValido()
    {
        var validator = new UpdateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(ValidUpdateCommand());
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UpdateValidator_IdEnCero_DeberiaFallar()
    {
        var validator = new UpdateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(ValidUpdateCommand() with { IdUsuario = 0 });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task UpdateValidator_PasswordMenos8CharsPresente_DeberiaFallar()
    {
        var validator = new UpdateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(ValidUpdateCommand() with { Password = "short" });
        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task UpdateValidator_PasswordNulo_DeberiaSerValido()
    {
        var validator = new UpdateUsuarioCommandValidator();
        var result = await validator.ValidateAsync(ValidUpdateCommand() with { Password = null });
        Assert.True(result.IsValid);
    }

    // ─── DeleteUsuarioCommand ────────────────────────────────────────────────

    [Fact]
    public async Task DeleteValidator_IdValido_DeberiaSerValido()
    {
        var validator = new DeleteUsuarioCommandValidator();
        var result = await validator.ValidateAsync(new DeleteUsuarioCommand(1));
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteValidator_IdInvalido_DeberiaFallar(int id)
    {
        var validator = new DeleteUsuarioCommandValidator();
        var result = await validator.ValidateAsync(new DeleteUsuarioCommand(id));
        Assert.False(result.IsValid);
    }

    // ─── GetUsuarioByIdQuery ─────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdValidator_IdValido_DeberiaSerValido()
    {
        var validator = new GetUsuarioByIdQueryValidator();
        var result = await validator.ValidateAsync(new GetUsuarioByIdQuery(5));
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task GetByIdValidator_IdCero_DeberiaFallar()
    {
        var validator = new GetUsuarioByIdQueryValidator();
        var result = await validator.ValidateAsync(new GetUsuarioByIdQuery(0));
        Assert.False(result.IsValid);
    }
}
