namespace Notificaciones;

public interface IObservador
{
    void Actualizar(string evento);
}

public class RegistroAuditoria : IObservador
{
    public List<string> Lineas { get; } = new();

    public void Actualizar(string evento) => Lineas.Add(evento);
}

public class ContadorEnvios : IObservador
{
    public int Total { get; private set; }

    public void Actualizar(string evento) => Total++;
}
