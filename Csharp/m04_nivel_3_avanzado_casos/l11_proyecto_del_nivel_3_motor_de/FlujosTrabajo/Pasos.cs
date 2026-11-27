namespace FlujosTrabajo;

public interface IVisitante
{
    string VisitarAprobacion(PasoAprobacion paso);
    string VisitarAutomatico(PasoAutomatico paso);
}

public abstract class Paso
{
    public string Nombre { get; }

    protected Paso(string nombre)
    {
        Nombre = nombre;
    }

    public abstract string Aceptar(IVisitante visitante);
}

public class PasoAprobacion : Paso
{
    public string Rol { get; }

    public PasoAprobacion(string nombre, string rol) : base(nombre)
    {
        Rol = rol;
    }

    public override string Aceptar(IVisitante visitante) => visitante.VisitarAprobacion(this);
}

public class PasoAutomatico : Paso
{
    public string Accion { get; }

    public PasoAutomatico(string nombre, string accion) : base(nombre)
    {
        Accion = accion;
    }

    public override string Aceptar(IVisitante visitante) => visitante.VisitarAutomatico(this);
}

public class VisitanteDescripcion : IVisitante
{
    public string VisitarAprobacion(PasoAprobacion paso) => $"Aprobar '{paso.Nombre}' ({paso.Rol})";

    public string VisitarAutomatico(PasoAutomatico paso) => $"Ejecutar '{paso.Nombre}' -> {paso.Accion}";
}

public class VisitanteContador : IVisitante
{
    public int Aprobaciones { get; private set; }
    public int Automaticos { get; private set; }

    public string VisitarAprobacion(PasoAprobacion paso)
    {
        Aprobaciones++;
        return "";
    }

    public string VisitarAutomatico(PasoAutomatico paso)
    {
        Automaticos++;
        return "";
    }
}
