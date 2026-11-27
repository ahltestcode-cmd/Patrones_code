public class ErrorAgenda : Exception
{
    public ErrorAgenda(string mensaje) : base(mensaje) { }
}

public record Contacto(string Nombre, string Correo);
