using AppFacturacion.Domain.Entities;

namespace AppFacturacion.UnitTests.Domain;

public sealed class UsuarioTests
{
    [Fact]
    public void Create_DeberiaEstablecerPropiedadesCorrectamente()
    {
        var usuario = Usuario.Create("Ana García", "ana@empresa.com", "hashed_password", "Administrador");

        Assert.Equal("Ana García", usuario.Nombre);
        Assert.Equal("ana@empresa.com", usuario.Correo);
        Assert.Equal("hashed_password", usuario.Password);
        Assert.Equal("Administrador", usuario.Rol);
        Assert.True(usuario.Estado);
        Assert.True(usuario.FechaCreacion <= DateTime.UtcNow);
    }

    [Fact]
    public void SoftDelete_DeberiaEstablecerEstadoEnFalso()
    {
        var usuario = Usuario.Create("Ana García", "ana@empresa.com", "hash", "Administrador");

        usuario.SoftDelete();

        Assert.False(usuario.Estado);
    }

    [Fact]
    public void Update_DeberiaActualizarTodosLosCampos()
    {
        var usuario = Usuario.Create("Ana García", "ana@empresa.com", "hash_original", "Administrador");

        usuario.Update("Pedro López", "pedro@empresa.com", "hash_nuevo", "Facturador", false);

        Assert.Equal("Pedro López", usuario.Nombre);
        Assert.Equal("pedro@empresa.com", usuario.Correo);
        Assert.Equal("hash_nuevo", usuario.Password);
        Assert.Equal("Facturador", usuario.Rol);
        Assert.False(usuario.Estado);
    }

    [Fact]
    public void Update_CuandoPasswordEsNull_NoDeberiaModificarPassword()
    {
        var usuario = Usuario.Create("Ana García", "ana@empresa.com", "hash_original", "Administrador");

        usuario.Update("Ana García", "ana@empresa.com", null, "Administrador", true);

        Assert.Equal("hash_original", usuario.Password);
    }

    [Fact]
    public void Update_CuandoPasswordEsVacio_NoDeberiaModificarPassword()
    {
        var usuario = Usuario.Create("Ana García", "ana@empresa.com", "hash_original", "Administrador");

        usuario.Update("Ana García", "ana@empresa.com", "   ", "Administrador", true);

        Assert.Equal("hash_original", usuario.Password);
    }

    [Fact]
    public void Create_EstadoInicialDeberiaSerActivo()
    {
        var usuario = Usuario.Create("Test", "test@test.com", "hash", "Bodeguero");

        Assert.True(usuario.Estado);
    }
}
