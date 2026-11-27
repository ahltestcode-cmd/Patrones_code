using System;
using System.Collections.Generic;

public class RepositorioMemoria : IRepositorioUsuarios
{
    private readonly Dictionary<string, Usuario> _datos = new();

    public bool Existe(string email) => _datos.ContainsKey(email);

    public void Guardar(Usuario usuario) => _datos[usuario.Email] = usuario;
}

public class NotificadorConsola : INotificador
{
    public void Avisar(string mensaje) => Console.WriteLine($"[aviso] {mensaje}");
}
