using System;

abstract class Manejador
{
    private Manejador? _siguiente;

    public Manejador EstablecerSiguiente(Manejador siguiente)
    {
        _siguiente = siguiente;
        return siguiente; // permite encadenar
    }

    public abstract string Manejar(int gravedad);

    protected string Pasar(int gravedad)
    {
        if (_siguiente is null)
            return "Sin manejador: escalar a dirección";
        return _siguiente.Manejar(gravedad);
    }
}

class Chatbot : Manejador
{
    public override string Manejar(int gravedad) =>
        gravedad <= 1 ? "Nivel 1: resuelto por el chatbot" : Pasar(gravedad);
}

class Tecnico : Manejador
{
    public override string Manejar(int gravedad) =>
        gravedad <= 3 ? "Nivel 2: resuelto por un técnico" : Pasar(gravedad);
}

class Ingeniero : Manejador
{
    public override string Manejar(int gravedad) =>
        gravedad <= 5 ? "Nivel 3: resuelto por un ingeniero" : Pasar(gravedad);
}

class Programa
{
    static void Main()
    {
        var chatbot = new Chatbot();
        chatbot.EstablecerSiguiente(new Tecnico()).EstablecerSiguiente(new Ingeniero());

        Console.WriteLine(chatbot.Manejar(1)); // Nivel 1: resuelto por el chatbot
        Console.WriteLine(chatbot.Manejar(3)); // Nivel 2: resuelto por un técnico
        Console.WriteLine(chatbot.Manejar(5)); // Nivel 3: resuelto por un ingeniero
        Console.WriteLine(chatbot.Manejar(9)); // Sin manejador: escalar a dirección
    }
}
