using Ejercicios;
using Xunit;

namespace Ejercicios.Tests;

public class PruebasEjerciciosTests
{
    private static Validador Cadena() => new LongitudMinima(6, new ContieneDigito(new SinEspacios()));

    // Nivel 0
    [Fact]
    public void AreaRectangulo() => Assert.Equal(6.0, new Rectangulo(2, 3).Area(), 9);

    [Fact]
    public void AreaCirculo() => Assert.Equal(4 * Math.PI, new Circulo(2).Area(), 9);

    [Fact]
    public void AreaTotalMezcla()
    {
        var total = Calculos.AreaTotal(new IForma[] { new Rectangulo(2, 3), new Circulo(1) });
        Assert.Equal(6 + Math.PI, total, 9);
    }

    [Fact]
    public void AreaTotalListaVaciaEsCero() => Assert.Equal(0.0, Calculos.AreaTotal(new List<IForma>()));

    [Fact]
    public void MedidaCeroEsValida()
    {
        Assert.Equal(0.0, new Rectangulo(0, 5).Area());
        Assert.Equal(0.0, new Circulo(0).Area());
    }

    [Fact]
    public void MedidasNegativasSeRechazan()
    {
        Assert.Throws<ArgumentException>(() => new Rectangulo(-1, 2));
        Assert.Throws<ArgumentException>(() => new Rectangulo(2, -1));
        Assert.Throws<ArgumentException>(() => new Circulo(-1));
    }

    // Nivel 1
    [Fact]
    public void CostesPorEstrategiaConPeso4()
    {
        Assert.Equal(5.0, new EnvioEstandar().Coste(4), 9);
        Assert.Equal(12.0, new EnvioExpress().Coste(4), 9);
        Assert.Equal(0.0, new Recogida().Coste(4), 9);
    }

    [Fact]
    public void CostesConPesoCero()
    {
        Assert.Equal(3.0, new EnvioEstandar().Coste(0), 9);
        Assert.Equal(8.0, new EnvioExpress().Coste(0), 9);
        Assert.Equal(0.0, new Recogida().Coste(0), 9);
    }

    [Fact]
    public void CambiarEstrategiaEnEjecucion()
    {
        var envio = new Envio(new EnvioEstandar());
        Assert.Equal(5.0, envio.Coste(4), 9);
        envio.Cambiar(new EnvioExpress());
        Assert.Equal(12.0, envio.Coste(4), 9);
        envio.Cambiar(new Recogida());
        Assert.Equal(0.0, envio.Coste(4), 9);
    }

    // Nivel 2
    [Fact]
    public void TextoSinDecorar() => Assert.Equal("hola", new TextoSimple("hola").Render());

    [Fact]
    public void ElOrdenDeApiladoCambiaElResultado()
    {
        Assert.Equal("[hola]!", new Exclamacion(new Corchetes(new TextoSimple("hola"))).Render());
        Assert.Equal("[hola!]", new Corchetes(new Exclamacion(new TextoSimple("hola"))).Render());
    }

    [Fact]
    public void DecoradoresRepetidos()
    {
        Assert.Equal("[[hola]]", new Corchetes(new Corchetes(new TextoSimple("hola"))).Render());
        Assert.Equal("hola!!", new Exclamacion(new Exclamacion(new TextoSimple("hola"))).Render());
    }

    // Nivel 3
    [Fact]
    public void ContrasenaValida() => Assert.Null(Cadena().Validar("abcdef1"));

    [Fact]
    public void LongitudExactaEsValida() => Assert.Null(Cadena().Validar("abcde1"));

    [Fact]
    public void LongitudJustoPorDebajoFalla() => Assert.Equal("Mínimo 6 caracteres", Cadena().Validar("abcd1"));

    [Fact]
    public void CadenaVaciaFallaPorLongitud() => Assert.Equal("Mínimo 6 caracteres", Cadena().Validar(""));

    [Fact]
    public void CadaEslabonAportaSuError()
    {
        Assert.Equal("Mínimo 6 caracteres", Cadena().Validar("abc"));
        Assert.Equal("Falta un dígito", Cadena().Validar("abcdefg"));
        Assert.Equal("No debe tener espacios", Cadena().Validar("abc def1"));
    }

    [Fact]
    public void ElOrdenDeLaCadenaImporta() => Assert.Equal("Falta un dígito", Cadena().Validar("abc def"));

    [Fact]
    public void LongitudMinimaConOtroMinimo()
    {
        Assert.Equal("Mínimo 3 caracteres", new LongitudMinima(3).Validar("ab"));
        Assert.Null(new LongitudMinima(3).Validar("abc"));
    }

    // Nivel 4
    [Fact]
    public void CrearAsignaIdsConsecutivos()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        Assert.Equal(new Tarea(1, "a", false), servicio.Crear("a"));
        Assert.Equal(new Tarea(2, "b", false), servicio.Crear("b"));
    }

    [Fact]
    public void CrearYListarPendientes()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        servicio.Crear("a");
        servicio.Crear("b");
        Assert.Equal(new[] { "a", "b" }, servicio.Pendientes().Select(t => t.Titulo).ToArray());
    }

    [Fact]
    public void CompletarQuitaDePendientes()
    {
        var repo = new RepositorioMemoria();
        var servicio = new ServicioTareas(repo);
        servicio.Crear("a");
        servicio.Crear("b");
        servicio.Completar(1);
        Assert.Equal(new[] { "b" }, servicio.Pendientes().Select(t => t.Titulo).ToArray());
        Assert.True(repo.Obtener(1)!.Hecha);
    }

    [Fact]
    public void CompletarTodasDejaPendientesVacio()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        servicio.Crear("a");
        servicio.Completar(1);
        servicio.Completar(1);
        Assert.Empty(servicio.Pendientes());
    }

    [Fact]
    public void CompletarInexistenteFalla()
    {
        var servicio = new ServicioTareas(new RepositorioMemoria());
        Assert.Throws<KeyNotFoundException>(() => servicio.Completar(9));
    }

    [Fact]
    public void RepositorioVacioDevuelveNull() => Assert.Null(new RepositorioMemoria().Obtener(1));

    private class RepoFalso : IRepositorioTareas
    {
        public List<Tarea> Guardadas { get; } = new();
        public void Guardar(Tarea tarea) => Guardadas.Add(tarea);
        public Tarea? Obtener(int id) => null;
        public IReadOnlyList<Tarea> Listar() => Guardadas;
    }

    [Fact]
    public void ElServicioUsaElRepositorioInyectado()
    {
        var repo = new RepoFalso();
        new ServicioTareas(repo).Crear("x");
        Assert.Single(repo.Guardadas);
        Assert.Equal(new Tarea(1, "x"), repo.Guardadas[0]);
    }
}
