// Continúa con las clases de la sección anterior
class CanalFalso : ICanal
{
    public System.Collections.Generic.List<string> Recibidos = new();
    public string Enviar(string m) { Recibidos.Add(m); return "ok"; }
}

class AvisoDePrueba : Aviso
{
    public CanalFalso Canal = new CanalFalso();
    protected override ICanal CrearCanal() => Canal;
}

class Prueba
{
    static void Main()
    {
        var aviso = new AvisoDePrueba();
        string resultado = aviso.Notificar("Hola");
        if (resultado != "ok" || aviso.Canal.Recibidos[0] != "Hola")
            throw new System.Exception("Falla");
        System.Console.WriteLine("Prueba superada"); // Prueba superada
    }
}
