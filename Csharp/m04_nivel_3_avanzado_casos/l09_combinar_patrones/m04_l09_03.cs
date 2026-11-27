using System;

public class Editor // ConcreteMediator
{
    private readonly Lienzo _lienzo;
    private Forma _seleccion;

    public Editor(Lienzo lienzo) { _lienzo = lienzo; }

    public void Notificar(object emisor, string evento, Forma datos = null)
    {
        if (evento == "seleccionar")
        {
            _seleccion = datos;
        }
        else if (evento == "duplicar" && _seleccion != null)
        {
            var copia = _seleccion.Clonar(); // Prototype
            copia.X += 10;
            _lienzo.Agregar(copia);
        }
    }
}

public class Boton // Colleague
{
    private readonly Editor _mediador;
    private readonly string _nombre;

    public Boton(Editor mediador, string nombre)
    {
        _mediador = mediador;
        _nombre = nombre;
    }

    public void Pulsar(Forma datos = null) => _mediador.Notificar(this, _nombre, datos);
}

public static class Programa3
{
    public static void Main()
    {
        var lienzo = new Lienzo();
        var render = new RenderTexto();
        var original = new CirculoV(0, 0, 2, render);
        lienzo.Agregar(original);

        var editor = new Editor(lienzo);
        new Boton(editor, "seleccionar").Pulsar(original);
        new Boton(editor, "duplicar").Pulsar();

        foreach (var forma in lienzo)
            Console.WriteLine(forma.Dibujar());
        // circulo(0,0,r=2)
        // circulo(10,0,r=2)
    }
}
