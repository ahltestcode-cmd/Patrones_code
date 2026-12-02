using System.Globalization;

namespace Tienda;

public class Registro
{
    private static Registro? _instancia;

    public List<(string Cliente, double Total)> Pedidos { get; } = new();
    public List<string> Mensajes { get; } = new();

    public static Registro Obtener()
    {
        _instancia ??= new Registro();
        return _instancia;
    }

    public static void Reiniciar()
    {
        _instancia = null;
    }
}

public class GestorTienda
{
    public double Procesar(string cliente, double importe)
    {
        var registro = Registro.Obtener();
        double descuento;
        if (importe > 0)
        {
            if (cliente == "vip")
            {
                if (importe > 100)
                {
                    descuento = 0.25;
                }
                else
                {
                    descuento = 0.20;
                }
            }
            else if (cliente == "estandar")
            {
                if (importe >= 200)
                {
                    descuento = 0.05;
                }
                else
                {
                    descuento = 0.0;
                }
            }
            else if (cliente == "empleado")
            {
                descuento = 0.30;
            }
            else
            {
                throw new ArgumentException("cliente desconocido");
            }
        }
        else
        {
            throw new ArgumentException("importe invalido");
        }
        var total = Math.Round(importe * (1 - descuento), 2);
        registro.Pedidos.Add((cliente, total));
        registro.Mensajes.Add($"Pedido de {cliente}: {total.ToString("F2", CultureInfo.InvariantCulture)}");
        return total;
    }
}
