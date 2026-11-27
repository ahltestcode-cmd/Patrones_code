// Añade este método a la clase Program del ejemplo anterior y llámalo desde Main.
static void Probar()
{
    var vacia = new Carpeta("vacia");
    if (vacia.Tamano() != 0) throw new Exception("vacía debe ser 0");

    var a = new Archivo("a", 10);
    var c = new Carpeta("c")
        .Agregar(a)
        .Agregar(new Carpeta("sub").Agregar(new Archivo("b", 5)));
    if (c.Tamano() != 15) throw new Exception("debe ser 15");

    c.Quitar(a);
    if (c.Tamano() != 5) throw new Exception("debe ser 5");
    Console.WriteLine("OK"); // OK
}
