using System;
using System.Collections.Generic;

public sealed class Sistema
{
    private static readonly Lazy<Sistema> _i = new(() => new Sistema());
    public static Sistema Instancia => _i.Value;
    private Sistema() { }
    public List<string> Usuarios { get; } = new();
    public void Registrar(string nombre) => Usuarios.Add(nombre);
    public string Informe() => string.Join(\", \", Usuarios);
    public void EnviarBienvenida(string nombre) => Console.WriteLine($\"Hola {nombre}\");
}
