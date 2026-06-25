namespace AppFacturacion.Domain.Entities;

public sealed class Cliente
{
    private Cliente()
    {
    }

    private Cliente(string cedula, string nombre, string? telefono, string? direccion, string? correo)
    {
        Cedula = cedula;
        Nombre = nombre;
        Telefono = telefono;
        Direccion = direccion;
        Correo = correo;
        Estado = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public int IdCliente { get; private set; }

    public string Cedula { get; private set; } = string.Empty;

    public string Nombre { get; private set; } = string.Empty;

    public string? Telefono { get; private set; }

    public string? Direccion { get; private set; }

    public string? Correo { get; private set; }

    public bool Estado { get; private set; }

    public DateTime FechaCreacion { get; private set; }

    public static Cliente Create(string cedula, string nombre, string? telefono, string? direccion, string? correo)
        => new(cedula, nombre, telefono, direccion, correo);

    public void Update(string cedula, string nombre, string? telefono, string? direccion, string? correo, bool estado)
    {
        Cedula = cedula;
        Nombre = nombre;
        Telefono = telefono;
        Direccion = direccion;
        Correo = correo;
        Estado = estado;
    }

    public void SoftDelete() => Estado = false;
}
