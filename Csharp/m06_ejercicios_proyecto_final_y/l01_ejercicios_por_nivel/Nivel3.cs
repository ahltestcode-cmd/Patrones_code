namespace Ejercicios;

public abstract class Validador
{
    private readonly Validador? _siguiente;

    protected Validador(Validador? siguiente)
    {
        _siguiente = siguiente;
    }

    public string? Validar(string texto)
    {
        var error = Comprobar(texto);
        if (error != null)
        {
            return error;
        }
        return _siguiente?.Validar(texto);
    }

    protected abstract string? Comprobar(string texto);
}

public class LongitudMinima : Validador
{
    private readonly int _minimo;

    public LongitudMinima(int minimo, Validador? siguiente = null) : base(siguiente)
    {
        _minimo = minimo;
    }

    protected override string? Comprobar(string texto) =>
        texto.Length < _minimo ? $"Mínimo {_minimo} caracteres" : null;
}

public class ContieneDigito : Validador
{
    public ContieneDigito(Validador? siguiente = null) : base(siguiente) { }

    protected override string? Comprobar(string texto) =>
        texto.Any(char.IsDigit) ? null : "Falta un dígito";
}

public class SinEspacios : Validador
{
    public SinEspacios(Validador? siguiente = null) : base(siguiente) { }

    protected override string? Comprobar(string texto) =>
        texto.Contains(' ') ? "No debe tener espacios" : null;
}
