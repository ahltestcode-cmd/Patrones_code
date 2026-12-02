class Program
{
    static void Main(string[] args)
    {
        string canal = args.Length > 0 ? args[0] : "sms";
        IEmisor emisor = canal == "sms" ? new EmisorSms() : new EmisorCorreo();
        var servicio = new ServicioBienvenida(emisor); // montaje en un único sitio
        servicio.DarBienvenida("marta");
        // Salida (sin argumentos): SMS a marta: Hola, marta
    }
}
