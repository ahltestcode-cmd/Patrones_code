namespace FlujosTrabajo;

public abstract class Regla
{
    private Regla? _siguiente;

    public Regla Enlazar(Regla siguiente)
    {
        _siguiente = siguiente;
        return siguiente;
    }

    public string? Validar(Solicitud solicitud)
    {
        var error = Comprobar(solicitud);
        if (error != null)
        {
            return error;
        }
        return _siguiente?.Validar(solicitud);
    }

    protected abstract string? Comprobar(Solicitud solicitud);
}

public class ReglaSolicitante : Regla
{
    protected override string? Comprobar(Solicitud solicitud) =>
        string.IsNullOrWhiteSpace(solicitud.Solicitante) ? "Falta el solicitante" : null;
}

public class ReglaImportePositivo : Regla
{
    protected override string? Comprobar(Solicitud solicitud) =>
        solicitud.Importe <= 0 ? "El importe debe ser positivo" : null;
}

public class ReglaLimite : Regla
{
    private readonly decimal _maximo;

    public ReglaLimite(decimal maximo)
    {
        _maximo = maximo;
    }

    protected override string? Comprobar(Solicitud solicitud) =>
        solicitud.Importe > _maximo ? $"El importe supera el límite de {_maximo}" : null;
}
