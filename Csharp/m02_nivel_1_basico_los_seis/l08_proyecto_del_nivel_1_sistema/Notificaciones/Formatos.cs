namespace Notificaciones;

public interface IFormato
{
    string DarFormato(Mensaje mensaje);
}

public class FormatoPlano : IFormato
{
    public string DarFormato(Mensaje m) =>
        $"[{m.Prioridad.ToUpperInvariant()}] {m.Asunto}: {m.Cuerpo}";
}

public class FormatoHtml : IFormato
{
    public string DarFormato(Mensaje m) =>
        $"<h1>{m.Asunto}</h1><p>{m.Cuerpo}</p>";
}
