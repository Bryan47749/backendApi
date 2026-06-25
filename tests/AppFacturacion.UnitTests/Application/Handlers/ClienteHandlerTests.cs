using AppFacturacion.Application.Abstractions.Persistence;
using AppFacturacion.Application.Common.Models;
using AppFacturacion.Application.Features.Clientes;
using AppFacturacion.Application.Features.Clientes.Commands;
using AppFacturacion.Application.Features.Clientes.Queries;
using AppFacturacion.Domain.Entities;
using NSubstitute;

namespace AppFacturacion.UnitTests.Application.Handlers;

public sealed class ClienteHandlerTests
{
    private static Cliente BuildCliente(string cedula = "0102030405", string nombre = "Carlos Pérez") =>
        Cliente.Create(cedula, nombre, "0991234567", "Av. Principal", "carlos@correo.com");

    // ─── CreateClienteCommand ────────────────────────────────────────────────

    [Fact]
    public async Task Create_CuandoCedulaNoExiste_DeberiaRetornarExito()
    {
        var repo = Substitute.For<IClienteRepository>();

        repo.GetByCedulaAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns((Cliente?)null);

        var handler = new CreateClienteCommandHandler(repo);
        var command = new CreateClienteCommand("0102030405", "Carlos Pérez", "0991234567", "Av. Principal", "carlos@correo.com");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("0102030405", result.Value.Cedula);
        Assert.Equal("Carlos Pérez", result.Value.Nombre);
        Assert.True(result.Value.Estado);
        await repo.Received(1).AddAsync(Arg.Any<Cliente>(), Arg.Any<CancellationToken>());
        await repo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_CuandoCedulaYaExiste_DeberiaRetornarCedulaDuplicada()
    {
        var repo = Substitute.For<IClienteRepository>();

        repo.GetByCedulaAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns(BuildCliente());

        var handler = new CreateClienteCommandHandler(repo);
        var command = new CreateClienteCommand("0102030405", "Otro Cliente", null, null, null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ClienteErrors.CedulaDuplicada.Code, result.Error.Code);
        await repo.DidNotReceive().AddAsync(Arg.Any<Cliente>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_DebeNormalizarCorreoAMinusculas()
    {
        var repo = Substitute.For<IClienteRepository>();
        Cliente? capturedCliente = null;

        repo.GetByCedulaAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns((Cliente?)null);
        await repo.AddAsync(Arg.Do<Cliente>(c => capturedCliente = c), Arg.Any<CancellationToken>());

        var handler = new CreateClienteCommandHandler(repo);
        await handler.Handle(
            new CreateClienteCommand("0102030405", "Carlos", null, null, "CARLOS@CORREO.COM"),
            CancellationToken.None);

        Assert.Equal("carlos@correo.com", capturedCliente?.Correo);
    }

    // ─── UpdateClienteCommand ────────────────────────────────────────────────

    [Fact]
    public async Task Update_CuandoClienteExiste_DeberiaRetornarExito()
    {
        var repo = Substitute.For<IClienteRepository>();
        var cliente = BuildCliente();

        repo.GetByIdAsync(1, false, Arg.Any<CancellationToken>()).Returns(cliente);
        repo.GetByCedulaAsync(Arg.Any<string>(), Arg.Any<int?>(), Arg.Any<CancellationToken>())
            .Returns((Cliente?)null);

        var handler = new UpdateClienteCommandHandler(repo);
        var command = new UpdateClienteCommand(1, "9999999999", "Nuevo Nombre", null, null, null, true);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("9999999999", result.Value.Cedula);
        Assert.Equal("Nuevo Nombre", result.Value.Nombre);
        await repo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_CuandoClienteNoExiste_DeberiaRetornarNotFound()
    {
        var repo = Substitute.For<IClienteRepository>();

        repo.GetByIdAsync(Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns((Cliente?)null);

        var handler = new UpdateClienteCommandHandler(repo);
        var result = await handler.Handle(
            new UpdateClienteCommand(99, "0000000000", "Test", null, null, null, true),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ClienteErrors.NotFound.Code, result.Error.Code);
    }

    [Fact]
    public async Task Update_CuandoCedulaDuplicadaEnOtroCliente_DeberiaRetornarError()
    {
        var repo = Substitute.For<IClienteRepository>();
        var cliente = BuildCliente();
        var otroCliente = BuildCliente("9999999999", "Otro");

        repo.GetByIdAsync(1, false, Arg.Any<CancellationToken>()).Returns(cliente);
        repo.GetByCedulaAsync("0102030405", 1, Arg.Any<CancellationToken>())
            .Returns(otroCliente);

        var handler = new UpdateClienteCommandHandler(repo);
        var result = await handler.Handle(
            new UpdateClienteCommand(1, "0102030405", "Test", null, null, null, true),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ClienteErrors.CedulaDuplicada.Code, result.Error.Code);
    }

    // ─── DeleteClienteCommand ────────────────────────────────────────────────

    [Fact]
    public async Task Delete_CuandoClienteExiste_DeberiaRealizarSoftDelete()
    {
        var repo = Substitute.For<IClienteRepository>();
        var cliente = BuildCliente();

        repo.GetByIdAsync(1, false, Arg.Any<CancellationToken>()).Returns(cliente);

        var handler = new DeleteClienteCommandHandler(repo);
        var result = await handler.Handle(new DeleteClienteCommand(1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.False(cliente.Estado);
        await repo.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_CuandoClienteNoExiste_DeberiaRetornarNotFound()
    {
        var repo = Substitute.For<IClienteRepository>();

        repo.GetByIdAsync(Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns((Cliente?)null);

        var handler = new DeleteClienteCommandHandler(repo);
        var result = await handler.Handle(new DeleteClienteCommand(99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ClienteErrors.NotFound.Code, result.Error.Code);
        await repo.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    // ─── GetClienteByIdQuery ─────────────────────────────────────────────────

    [Fact]
    public async Task GetById_CuandoClienteExiste_DeberiaRetornarDto()
    {
        var repo = Substitute.For<IClienteRepository>();
        var cliente = BuildCliente();

        repo.GetByIdAsync(1, true, Arg.Any<CancellationToken>()).Returns(cliente);

        var handler = new GetClienteByIdQueryHandler(repo);
        var result = await handler.Handle(new GetClienteByIdQuery(1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("0102030405", result.Value.Cedula);
        Assert.Equal("Carlos Pérez", result.Value.Nombre);
    }

    [Fact]
    public async Task GetById_CuandoClienteNoExiste_DeberiaRetornarNotFound()
    {
        var repo = Substitute.For<IClienteRepository>();

        repo.GetByIdAsync(Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns((Cliente?)null);

        var handler = new GetClienteByIdQueryHandler(repo);
        var result = await handler.Handle(new GetClienteByIdQuery(99), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ClienteErrors.NotFound.Code, result.Error.Code);
    }
}
