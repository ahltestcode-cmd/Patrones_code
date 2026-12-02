using Ejercicios;

var total = 0;
var fallos = 0;

void Comprobar(string nombre, bool condicion)
{
    total++;
    if (!condicion)
    {
        fallos++;
        Console.WriteLine($"FALLA: {nombre}");
    }
}

bool Lanza<T>(Action accion) where T : Exception
{
    try { accion(); }
    catch (T) { return true; }
    return false;
}

bool Cerca(double a, double b) => Math.Abs(a - b) < 1e-9;

// Nivel 0
Comprobar("area rectangulo", Cerca(new Rectangulo(2, 3).Area(), 6));
Comprobar("area total mezcla", Cerca(Calculos.AreaTotal(new IForma[] { new Rectangulo(2, 3), new Circulo(1) }), 6 + Math.PI));
Comprobar("medida negativa falla", Lanza<ArgumentException>(() => new Rectangulo(-1, 2)));

Console.WriteLine($"{total - fallos}/{total} comprobaciones correctas");
return fallos == 0 ? 0 : 1;
