// Añade este método a la clase Programa y llámalo desde Main
static void Probar()
{
    var a = Configuracion.Instancia;
    var b = Configuracion.Instancia;
    if (!ReferenceEquals(a, b)) throw new Exception("deben ser la misma instancia");
    a.Idioma = "fr";
    if (b.Idioma != "fr") throw new Exception("el cambio debe verse en ambas");
    Console.WriteLine("OK");   // OK
}
