namespace AppFacturacion.Domain.Entities;

public sealed class Usuario
{
    private Usuario()
    {
    }

    private Usuario(string nombre, string correo, string password, string rol)
    {
        Nombre = nombre;
        Correo = correo;
        Password = password;
        Rol = rol;
        Estado = true;
        FechaCreacion = DateTime.UtcNow;
    }

    public int IdUsuario { get; private set; }

    public string Nombre { get; private set; } = string.Empty;

    public string Correo { get; private set; } = string.Empty;

    public string Password { get; private set; } = string.Empty;

    public string Rol { get; private set; } = string.Empty;

    public bool Estado { get; private set; }

    public DateTime FechaCreacion { get; private set; }

    public static Usuario Create(string nombre, string correo, string passwordHash, string rol)
        => new(nombre, correo, passwordHash, rol);

    public void Update(string nombre, string correo, string? passwordHash, string rol, bool estado)
    {
        Nombre = nombre;
        Correo = correo;
        Rol = rol;
        Estado = estado;

        if (!string.IsNullOrWhiteSpace(passwordHash))
        {
            Password = passwordHash;
        }
    }

    public void SoftDelete() => Estado = false;
}
