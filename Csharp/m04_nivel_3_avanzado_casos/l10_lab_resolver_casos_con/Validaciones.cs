namespace Lab;

public record Registro(string Nombre, string Email, int Edad);

public abstract class Manejador
{
    private Manejador? _siguiente;

    public Manejador Enlazar(Manejador siguiente)
    {
        _siguiente = siguiente;
        return siguiente;
    }

    public string? Validar(Registro registro)
    {
        var error = Comprobar(registro);
        if (error != null) return error;
        return _siguiente?.Validar(registro);
    }

    protected abstract string? Comprobar(Registro registro);
}

public class NombreObligatorio : Manejador
{
    protected override string? Comprobar(Registro registro) =>
        string.IsNullOrWhiteSpace(registro.Nombre) ? "El nombre es obligatorio" : null;
}

public class EmailValido : Manejador
{
    protected override string? Comprobar(Registro registro) =>
        registro.Email.Contains('@') ? null : "El email no es válido";
}

public class EdadMinima : Manejador
{
    private readonly int _minima;

    public EdadMinima(int minima = 18) => _minima = minima;

    protected override string? Comprobar(Registro registro) =>
        registro.Edad < _minima ? $"Edad mínima: {_minima}" : null;
}

public static class Validaciones
{
    public static Manejador CrearCadena()
    {
        var nombre = new NombreObligatorio();
        nombre.Enlazar(new EmailValido()).Enlazar(new EdadMinima());
        return nombre;
    }
}
