using AppFacturacion.Domain.Entities;

namespace AppFacturacion.UnitTests.Domain;

public sealed class ClienteTests
{
    [Fact]
    public void Create_DeberiaEstablecerPropiedadesCorrectamente()
    {
        var cliente = Cliente.Create("0102030405", "Carlos Pérez", "0991234567", "Av. Principal 123", "carlos@correo.com");

        Assert.Equal("0102030405", cliente.Cedula);
        Assert.Equal("Carlos Pérez", cliente.Nombre);
        Assert.Equal("0991234567", cliente.Telefono);
        Assert.Equal("Av. Principal 123", cliente.Direccion);
        Assert.Equal("carlos@correo.com", cliente.Correo);
        Assert.True(cliente.Estado);
        Assert.True(cliente.FechaCreacion <= DateTime.UtcNow);
    }

    [Fact]
    public void Create_ConCamposOpcionalesNulos_DeberiaFuncionarCorrectamente()
    {
        var cliente = Cliente.Create("0102030405", "Carlos Pérez", null, null, null);

        Assert.Equal("0102030405", cliente.Cedula);
        Assert.Equal("Carlos Pérez", cliente.Nombre);
        Assert.Null(cliente.Telefono);
        Assert.Null(cliente.Direccion);
        Assert.Null(cliente.Correo);
    }

    [Fact]
    public void SoftDelete_DeberiaEstablecerEstadoEnFalso()
    {
        var cliente = Cliente.Create("0102030405", "Carlos Pérez", null, null, null);

        cliente.SoftDelete();

        Assert.False(cliente.Estado);
    }

    [Fact]
    public void Update_DeberiaActualizarTodosLosCampos()
    {
        var cliente = Cliente.Create("0102030405", "Carlos Pérez", null, null, null);

        cliente.Update("9999999999", "Laura Sánchez", "0998765432", "Calle Nueva 456", "laura@correo.com", false);

        Assert.Equal("9999999999", cliente.Cedula);
        Assert.Equal("Laura Sánchez", cliente.Nombre);
        Assert.Equal("0998765432", cliente.Telefono);
        Assert.Equal("Calle Nueva 456", cliente.Direccion);
        Assert.Equal("laura@correo.com", cliente.Correo);
        Assert.False(cliente.Estado);
    }

    [Fact]
    public void Create_EstadoInicialDeberiaSerActivo()
    {
        var cliente = Cliente.Create("0102030405", "Test Cliente", null, null, null);

        Assert.True(cliente.Estado);
    }
}
