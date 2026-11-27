using System;

interface IMediador
{
    void Notificar(object emisor, string evento);
}

class Casilla
{
    private readonly IMediador _mediador;
    public bool Marcada { get; private set; }

    public Casilla(IMediador mediador) => _mediador = mediador;

    public void Marcar(bool valor)
    {
        Marcada = valor;
        _mediador.Notificar(this, "cambio");
    }
}

class Correo
{
    private readonly IMediador _mediador;
    public string Texto { get; private set; } = "";

    public Correo(IMediador mediador) => _mediador = mediador;

    public void Escribir(string texto)
    {
        Texto = texto;
        _mediador.Notificar(this, "cambio");
    }
}

class Boton
{
    public bool Activo { get; set; }
}

class MediadorFormulario : IMediador
{
    public Casilla Casilla { get; }
    public Correo Correo { get; }
    public Boton Boton { get; } = new Boton();

    public MediadorFormulario()
    {
        Casilla = new Casilla(this);
        Correo = new Correo(this);
    }

    public void Notificar(object emisor, string evento)
    {
        // Toda la regla vive aquí
        Boton.Activo = Casilla.Marcada && Correo.Texto != "";
    }
}

class Programa
{
    static void Main()
    {
        var form = new MediadorFormulario();
        Console.WriteLine(form.Boton.Activo); // False
        form.Casilla.Marcar(true);
        Console.WriteLine(form.Boton.Activo); // False (falta el correo)
        form.Correo.Escribir("ana@mail.com");
        Console.WriteLine(form.Boton.Activo); // True
        form.Casilla.Marcar(false);
        Console.WriteLine(form.Boton.Activo); // False
    }
}
