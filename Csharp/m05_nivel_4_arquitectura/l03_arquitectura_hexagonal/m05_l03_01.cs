using System;

public class Usuario
{
    public string Email { get; }
    public string Nombre { get; }

    public Usuario(string email, string nombre)
    {
        if (!email.Contains("@")) throw new ArgumentException("Email no válido");
        Email = email;
        Nombre = nombre;
    }
}

// Puertos de salida: los define el núcleo
public interface IRepositorioUsuarios
{
    bool Existe(string email);
    void Guardar(Usuario usuario);
}

public interface INotificador
{
    void Avisar(string mensaje);
}

// Puerto de entrada
public interface IRegistrarUsuario
{
    Usuario Ejecutar(string email, string nombre);
}

// Servicio de aplicación: implementa la entrada y usa las salidas
public class ServicioRegistro : IRegistrarUsuario
{
    private readonly IRepositorioUsuarios _repositorio;
    private readonly INotificador _notificador;

    public ServicioRegistro(IRepositorioUsuarios repositorio, INotificador notificador)
    {
        _repositorio = repositorio;
        _notificador = notificador;
    }

    public Usuario Ejecutar(string email, string nombre)
    {
        if (_repositorio.Existe(email))
            throw new InvalidOperationException("El email ya está registrado");
        var usuario = new Usuario(email, nombre);
        _repositorio.Guardar(usuario);
        _notificador.Avisar($"Bienvenido, {nombre}");
        return usuario;
    }
}
