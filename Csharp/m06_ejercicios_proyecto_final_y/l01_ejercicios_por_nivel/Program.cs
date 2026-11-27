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

Validador Cadena() => new LongitudMinima(6, new ContieneDigito(new SinEspacios()));

// Nivel 0
Comprobar("area rectangulo", Cerca(new Rectangulo(2, 3).Area(), 6));
Comprobar("area total mezcla", Cerca(Calculos.AreaTotal(new IForma[] { new Rectangulo(2, 3), new Circulo(1) }), 6 + Math.PI));
Comprobar("medida negativa falla", Lanza<ArgumentException>(() => new Rectangulo(-1, 2)));

// Nivel 1
Comprobar("costes por estrategia",
    Cerca(new EnvioEstandar().Coste(4), 5.0) && Cerca(new EnvioExpress().Coste(4), 12.0) && Cerca(new Recogida().Coste(4), 0.0));
var envio = new Envio(new EnvioEstandar());
var antes = envio.Coste(4);
envio.Cambiar(new EnvioExpress());
Comprobar("cambiar estrategia en ejecucion", Cerca(antes, 5.0) && Cerca(envio.Coste(4), 12.0));

// Nivel 2
Comprobar("apilar en un orden", new Exclamacion(new Corchetes(new TextoSimple("hola"))).Render() == "[hola]!");
Comprobar("orden inverso cambia resultado", new Corchetes(new Exclamacion(new TextoSimple("hola"))).Render() == "[hola!]");

// Nivel 3
Comprobar("contrasena valida", Cadena().Validar("abcdef1") == null);
Comprobar("se detiene en el primer error", Cadena().Validar("abc") == "Mínimo 6 caracteres");
Comprobar("cada eslabon aporta su error",
    Cadena().Validar("abcdefg") == "Falta un dígito" && Cadena().Validar("abc def1") == "No debe tener espacios");

// Nivel 4
var s1 = new ServicioTareas(new RepositorioMemoria());
s1.Crear("a");
s1.Crear("b");
Comprobar("crear y listar", string.Join(",", s1.Pendientes().Select(t => t.Titulo)) == "a,b");
var s2 = new ServicioTareas(new RepositorioMemoria());
s2.Crear("a");
s2.Crear("b");
s2.Completar(1);
Comprobar("completar quita de pendientes", string.Join(",", s2.Pendientes().Select(t => t.Titulo)) == "b");
Comprobar("completar inexistente falla", Lanza<KeyNotFoundException>(() => new ServicioTareas(new RepositorioMemoria()).Completar(9)));

Console.WriteLine($"{total - fallos}/{total} comprobaciones correctas");
return fallos == 0 ? 0 : 1;
