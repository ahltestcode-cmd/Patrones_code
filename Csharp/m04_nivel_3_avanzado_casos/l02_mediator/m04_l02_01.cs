using System;

class Casilla
{
    public bool Marcada { get; private set; }
    public Boton Boton { get; set; } = null!; // referencia directa al botón

    public void Marcar(bool valor)
    {
        Marcada = valor;
        Boton.Actualizar(); // la casilla conoce al botón
    }
}

class Correo
{
    public string Texto { get; private set; } = "";
    public Boton Boton { get; set; } = null!;

    public void Escribir(string texto)
    {
        Texto = texto;
        Boton.Actualizar();
    }
}

class Boton
{
    private readonly Casilla _casilla;
    private readonly Correo _correo;
    public bool Activo { get; private set; }

    public Boton(Casilla casilla, Correo correo)
    {
        _casilla = casilla;
        _correo = correo;
    }

    public void Actualizar() => Activo = _casilla.Marcada && _correo.Texto != "";
}

class Programa
{
    static void Main()
    {
        var casilla = new Casilla();
        var correo = new Correo();
        var boton = new Boton(casilla, correo);
        casilla.Boton = boton;
        correo.Boton = boton;
        casilla.Marcar(true);
        correo.Escribir("ana@mail.com");
        Console.WriteLine(boton.Activo); // True
    }
}
