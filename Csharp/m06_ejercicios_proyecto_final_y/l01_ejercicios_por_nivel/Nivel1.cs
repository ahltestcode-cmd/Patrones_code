namespace Ejercicios;

public interface IEstrategiaEnvio
{
    double Coste(double peso);
}

public class EnvioEstandar : IEstrategiaEnvio
{
    public double Coste(double peso) => 3.0 + 0.5 * peso;
}

public class EnvioExpress : IEstrategiaEnvio
{
    public double Coste(double peso) => 8.0 + 1.0 * peso;
}

public class Recogida : IEstrategiaEnvio
{
    public double Coste(double peso) => 0.0;
}

public class Envio
{
    private IEstrategiaEnvio _estrategia;

    public Envio(IEstrategiaEnvio estrategia)
    {
        _estrategia = estrategia;
    }

    public void Cambiar(IEstrategiaEnvio estrategia)
    {
        _estrategia = estrategia;
    }

    public double Coste(double peso) => _estrategia.Coste(peso);
}
