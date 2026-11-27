namespace Lab;

// Target: lo que espera el cliente.
public interface ITermometro
{
    double GradosCelsius();
}

// Adaptee: clase del proveedor, no se modifica.
public class SensorLegado
{
    private readonly double _lecturaF;
    public SensorLegado(double lecturaF) => _lecturaF = lecturaF;
    public double LeerFahrenheit() => _lecturaF;
}

public class AdaptadorSensorLegado : ITermometro
{
    private readonly SensorLegado _sensor;
    public AdaptadorSensorLegado(SensorLegado sensor) => _sensor = sensor;
    public double GradosCelsius() => (_sensor.LeerFahrenheit() - 32) * 5 / 9;
}
