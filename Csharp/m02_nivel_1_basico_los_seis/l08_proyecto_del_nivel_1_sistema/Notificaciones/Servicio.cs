namespace Notificaciones;

public class ServicioNotificaciones
{
    private readonly CreadorCanal _creador;
    private readonly List<IObservador> _observadores = new();

    public ServicioNotificaciones(CreadorCanal creador) { _creador = creador; }

    public void Suscribir(IObservador observador) => _observadores.Add(observador);

    public void Cancelar(IObservador observador) => _observadores.Remove(observador);

    public string Enviar(Mensaje mensaje)
    {
        var resultado = _creador.Enviar(mensaje);
        foreach (var observador in _observadores.ToList())
            observador.Actualizar(resultado);
        return resultado;
    }
}
