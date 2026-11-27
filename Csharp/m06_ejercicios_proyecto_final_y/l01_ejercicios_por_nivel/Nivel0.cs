namespace Ejercicios;

public interface IForma
{
    double Area();
}

public class Rectangulo : IForma
{
    private readonly double _ancho;
    private readonly double _alto;

    public Rectangulo(double ancho, double alto)
    {
        if (ancho < 0 || alto < 0)
        {
            throw new ArgumentException("Las medidas no pueden ser negativas");
        }
        _ancho = ancho;
        _alto = alto;
    }

    public double Area() => _ancho * _alto;
}

public class Circulo : IForma
{
    private readonly double _radio;

    public Circulo(double radio)
    {
        if (radio < 0)
        {
            throw new ArgumentException("Las medidas no pueden ser negativas");
        }
        _radio = radio;
    }

    public double Area() => Math.PI * _radio * _radio;
}

public static class Calculos
{
    public static double AreaTotal(IEnumerable<IForma> formas) => formas.Sum(f => f.Area());
}
