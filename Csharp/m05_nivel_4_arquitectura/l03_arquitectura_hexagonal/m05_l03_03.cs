using System;

public class AdaptadorConsola
{
    private readonly IRegistrarUsuario _casoDeUso; // puerto de entrada

    public AdaptadorConsola(IRegistrarUsuario casoDeUso) => _casoDeUso = casoDeUso;

    public void Procesar(string linea)
    {
        var partes = linea.Split(',');
        try
        {
            _casoDeUso.Ejecutar(partes[0].Trim(), partes[1].Trim());
            Console.WriteLine("OK");
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine($"Error: {error.Message}");
        }
    }
}

public static class Programa
{
    public static void Main()
    {
        var repositorio = new RepositorioMemoria();
        var servicio = new ServicioRegistro(repositorio, new NotificadorConsola());
        var consola = new AdaptadorConsola(servicio);
        consola.Procesar("ana@correo.com, Ana");
        consola.Procesar("ana@correo.com, Ana");
        // Salida:
        // [aviso] Bienvenido, Ana
        // OK
        // Error: El email ya está registrado
    }
}
