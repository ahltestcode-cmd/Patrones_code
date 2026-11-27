using Gestor;
using Xunit;

namespace Gestor.Tests;

public class GestorTests
{
    private static Tarea Nueva(string titulo, int prioridad = 3) =>
        new TareaBuilder().ConTitulo(titulo).ConPrioridad(prioridad).Construir();

    private static (ServicioTareas Servicio, List<string> Avisos) Montar()
    {
        var bus = new Publicador();
        var avisos = new List<string>();
        bus.Suscribir(avisos.Add);
        return (new ServicioTareas(new RepositorioMemoria(), bus), avisos);
    }

    // --- Dominio ---
    [Fact]
    public void Builder_valida_titulo_y_prioridad()
    {
        Assert.Throws<ArgumentException>(() => new TareaBuilder().Construir());
        Assert.Throws<ArgumentException>(() => new TareaBuilder().ConTitulo("x").ConPrioridad(9).Construir());
    }

    [Fact]
    public void Estados_validos_e_invalidos()
    {
        var t = Nueva("a");
        Assert.Throws<InvalidOperationException>(() => t.Completar());
        t.Iniciar();
        Assert.Same(Estado.EnCurso, t.EstadoActual);
        t.Completar();
        Assert.Equal("hecha", t.EstadoActual.Nombre);
        Assert.Throws<InvalidOperationException>(() => t.Iniciar());
    }

    [Fact]
    public void Clonar_es_independiente()
    {
        var t = new TareaBuilder().ConTitulo("a").ConEtiqueta("x").Construir();
        var c = t.Clonar();
        c.Etiquetas.Add("y");
        Assert.NotSame(t, c);
        Assert.Single(t.Etiquetas);
    }

    // --- Composite e Iterator ---
    [Fact]
    public void Grupo_anidado()
    {
        var a = Nueva("a");
        var b = Nueva("b");
        var c = Nueva("c");
        b.Iniciar();
        b.Completar();
        var g = new Grupo("G", new IComponente[] { a, new Grupo("H", new IComponente[] { b, c }) });
        Assert.Equal(2, g.Pendientes());
        Assert.Equal(new[] { "a", "b", "c" }, g.Recorrer().Select(t => t.Titulo));
        Assert.Equal(0, new Grupo("vacío").Pendientes());
    }

    // --- Repository: mismo contrato para memoria y archivo ---
    private static void ContratoRepositorio(IRepositorioTareas repo)
    {
        var t = Nueva("a");
        repo.Guardar(t);
        Assert.Equal(1, t.Id);
        var leida = repo.Obtener(1)!;
        leida.Titulo = "cambiada";
        Assert.Equal("a", repo.Obtener(1)!.Titulo);
        t.Iniciar();
        repo.Guardar(t);
        Assert.Same(Estado.EnCurso, repo.Obtener(1)!.EstadoActual);
        Assert.Single(repo.Listar());
        repo.Eliminar(1);
        Assert.Null(repo.Obtener(1));
        Assert.Empty(repo.Listar());
    }

    [Fact]
    public void Contrato_repositorio_memoria() => ContratoRepositorio(new RepositorioMemoria());

    [Fact]
    public void Contrato_repositorio_archivo()
    {
        var ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            ContratoRepositorio(new RepositorioArchivo(ruta));
        }
        finally
        {
            if (File.Exists(ruta)) File.Delete(ruta);
        }
    }

    // --- Servicio ---
    [Fact]
    public void Deshacer_y_rehacer_crear()
    {
        var (servicio, _) = Montar();
        servicio.Crear(Nueva("a"));
        Assert.Single(servicio.Listar());
        Assert.True(servicio.Deshacer());
        Assert.Empty(servicio.Listar());
        Assert.True(servicio.Rehacer());
        Assert.Single(servicio.Listar());
        Assert.False(servicio.Rehacer());
    }

    [Fact]
    public void Deshacer_iniciar_restaura_estado()
    {
        var (servicio, _) = Montar();
        var id = servicio.Crear(Nueva("a"));
        servicio.Iniciar(id);
        servicio.Deshacer();
        Assert.Same(Estado.Pendiente, servicio.Listar()[0].EstadoActual);
    }

    [Fact]
    public void Accion_nueva_vacia_rehacer()
    {
        var (servicio, _) = Montar();
        servicio.Crear(Nueva("a"));
        servicio.Deshacer();
        servicio.Crear(Nueva("b"));
        Assert.False(servicio.Rehacer());
    }

    [Fact]
    public void Accion_invalida_no_entra_en_el_historial()
    {
        var (servicio, _) = Montar();
        var id = servicio.Crear(Nueva("a"));
        Assert.Throws<InvalidOperationException>(() => servicio.Completar(id));
        Assert.True(servicio.Deshacer());
        Assert.Empty(servicio.Listar());
    }

    [Fact]
    public void Avisos()
    {
        var (servicio, avisos) = Montar();
        var id = servicio.Crear(Nueva("a"));
        servicio.Iniciar(id);
        Assert.Equal(new[] { "Creada: a", "a: pendiente -> en curso" }, avisos);
    }

    [Fact]
    public void Estrategias_de_orden()
    {
        var (servicio, _) = Montar();
        servicio.Crear(Nueva("b", 1));
        servicio.Crear(Nueva("a", 2));
        Assert.Equal(new[] { "b", "a" }, servicio.Listar().Select(t => t.Titulo));
        Assert.Equal(new[] { "a", "b" }, servicio.Listar(new PorTitulo()).Select(t => t.Titulo));
    }

    [Fact]
    public void Duplicar()
    {
        var (servicio, _) = Montar();
        var id = servicio.Crear(new TareaBuilder().ConTitulo("a").ConEtiqueta("x").Construir());
        servicio.Iniciar(id);
        var otro = servicio.Duplicar(id);
        var copia = servicio.Listar().Single(t => t.Id == otro);
        Assert.NotEqual(id, otro);
        Assert.Equal("a (copia)", copia.Titulo);
        Assert.Same(Estado.Pendiente, copia.EstadoActual);
        Assert.Equal(new[] { "x" }, copia.Etiquetas);
        Assert.Equal(2, servicio.Listar().Count);
    }
}
