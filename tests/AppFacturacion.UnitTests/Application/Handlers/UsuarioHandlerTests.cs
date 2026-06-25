using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Abstractions.Security;
using AppFacturacion.Application.Common.Models;
using AppFacturacion.Application.Features.Usuarios;
using AppFacturacion.Application.Features.Usuarios.Commands;
using AppFacturacion.Application.Features.Usuarios.Queries;
using AppFacturacion.Domain.Entities;
using NSubstitute;

namespace AppFacturacion.UnitTests.Application.Handlers;

public sealed class UsuarioHandlerTests
{
    private static Usuario BuildUsuario(string nombre = "Ana García", string correo = "ana@empresa.com") =>
        Usuario.Create(nombre, correo, "hashed_password", "Administrador");

    // ─── CreateUsuarioCommand ────────────────────────────────────────────────

    [Fact]
    public async Task Create_CuandoCorreoNoExiste_DeberiaRetornarExito()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var hasher = Substitute.For<IPasswordHasher>();

        repo.GetByCorreoAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);
        hasher.Hash(Arg.Any<string>()).Returns("hashed_password");

        var handler = new CreateUsuarioCommandHandler(repo, hasher);
        var command = new CreateUsuarioCommand("Ana García", "ana@empresa.com", "Password123!", "Administrador");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Ana García", result.Value.Nombre);
        Assert.Equal("ana@empresa.com", result.Value.Correo);
        Assert.Equal("Administrador", result.Value.Rol);
        Assert.True(result.Value.Estado);
        await repo.Received(1).AddAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>());
        await repo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_CuandoCorreoYaExiste_DeberiaRetornarCorreoDuplicado()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var hasher = Substitute.For<IPasswordHasher>();

        repo.GetByCorreoAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns(BuildUsuario());

        var handler = new CreateUsuarioCommandHandler(repo, hasher);
        var command = new CreateUsuarioCommand("Ana García", "ana@empresa.com", "Password123!", "Administrador");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UsuarioErrors.CorreoDuplicado.Code, result.Error.Code);
        await repo.DidNotReceive().AddAsync(Arg.Any<Usuario>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_DebeNormalizarCorreoAMinusculas()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        Usuario? capturedUsuario = null;

        repo.GetByCorreoAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);
        hasher.Hash(Arg.Any<string>()).Returns("hashed");
        await repo.AddAsync(Arg.Do<Usuario>(u => capturedUsuario = u), Arg.Any<CancellationToken>());

        var handler = new CreateUsuarioCommandHandler(repo, hasher);
        await handler.Handle(
            new CreateUsuarioCommand("Ana", "ANA@EMPRESA.COM", "Password123!", "Administrador"),
            CancellationToken.None);

        Assert.Equal("ana@empresa.com", capturedUsuario?.Correo);
    }

    // ─── UpdateUsuarioCommand ────────────────────────────────────────────────

    [Fact]
    public async Task Update_CuandoUsuarioExiste_DeberiaRetornarExito()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var usuario = BuildUsuario();

        repo.GetByIdAsync(1, false, Arg.Any<CancellationToken>()).Returns(usuario);
        repo.GetByCorreoAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);
        hasher.Hash(Arg.Any<string>()).Returns("new_hash");

        var handler = new UpdateUsuarioCommandHandler(repo, hasher);
        var command = new UpdateUsuarioCommand(1, "Ana Actualizada", "ana@empresa.com", "NewPass123!", "Facturador", true);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Ana Actualizada", result.Value.Nombre);
        Assert.Equal("Facturador", result.Value.Rol);
        await repo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_CuandoUsuarioNoExiste_DeberiaRetornarNotFound()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var hasher = Substitute.For<IPasswordHasher>();

        repo.GetByIdAsync(Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);

        var handler = new UpdateUsuarioCommandHandler(repo, hasher);
        var result = await handler.Handle(
            new UpdateUsuarioCommand(99, "Test", "test@test.com", null, "Administrador", true),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UsuarioErrors.NotFound.Code, result.Error.Code);
    }

    [Fact]
    public async Task Update_CuandoCorreoDuplicadoEnOtroUsuario_DeberiaRetornarError()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var hasher = Substitute.For<IPasswordHasher>();
        var usuario = BuildUsuario();
        var otraPersona = BuildUsuario("Otro", "otro@empresa.com");

        repo.GetByIdAsync(1, false, Arg.Any<CancellationToken>()).Returns(usuario);
        repo.GetByCorreoAsync("ana@empresa.com", 1, Arg.Any<CancellationToken>())
            .Returns(otraPersona);

        var handler = new UpdateUsuarioCommandHandler(repo, hasher);
        var result = await handler.Handle(
            new UpdateUsuarioCommand(1, "Ana", "ana@empresa.com", null, "Administrador", true),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UsuarioErrors.CorreoDuplicado.Code, result.Error.Code);
    }

    // ─── DeleteUsuarioCommand ────────────────────────────────────────────────

    [Fact]
    public async Task Delete_CuandoUsuarioExiste_DeberiaRealizarSoftDelete()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var usuario = BuildUsuario();

        repo.GetByIdAsync(1, false, Arg.Any<CancellationToken>()).Returns(usuario);

        var handler = new DeleteUsuarioCommandHandler(repo);
        var result = await handler.Handle(new DeleteUsuarioCommand(1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(usuario.Estado);
        await repo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_CuandoUsuarioNoExiste_DeberiaRetornarNotFound()
    {
        var repo = Substitute.For<IUsuarioRepository>();

        repo.GetByIdAsync(Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);

        var handler = new DeleteUsuarioCommandHandler(repo);
        var result = await handler.Handle(new DeleteUsuarioCommand(99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UsuarioErrors.NotFound.Code, result.Error.Code);
        await repo.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    // ─── GetUsuarioByIdQuery ─────────────────────────────────────────────────

    [Fact]
    public async Task GetById_CuandoUsuarioExiste_DeberiaRetornarDto()
    {
        var repo = Substitute.For<IUsuarioRepository>();
        var usuario = BuildUsuario();

        repo.GetByIdAsync(1, true, Arg.Any<CancellationToken>()).Returns(usuario);

        var handler = new GetUsuarioByIdQueryHandler(repo);
        var result = await handler.Handle(new GetUsuarioByIdQuery(1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Ana García", result.Value.Nombre);
        Assert.Equal("ana@empresa.com", result.Value.Correo);
    }

    [Fact]
    public async Task GetById_CuandoUsuarioNoExiste_DeberiaRetornarNotFound()
    {
        var repo = Substitute.For<IUsuarioRepository>();

        repo.GetByIdAsync(Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns((Usuario?)null);

        var handler = new GetUsuarioByIdQueryHandler(repo);
        var result = await handler.Handle(new GetUsuarioByIdQuery(99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(UsuarioErrors.NotFound.Code, result.Error.Code);
    }
}
