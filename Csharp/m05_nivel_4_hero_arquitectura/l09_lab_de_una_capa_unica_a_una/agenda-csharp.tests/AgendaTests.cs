using Xunit;

public class ServicioTests
{
    private static ServicioAgenda Nuevo() => new(new RepositorioMemoria());

    [Fact]
    public void AgregarValido_AparecenEnElListado()
    {
        var s = Nuevo();
        s.Agregar("Ana", "ana@x.com");
        Assert.Equal(new List<Contacto> { new("Ana", "ana@x.com") }, s.Listar());
    }

    [Fact]
    public void AgregarRecortaEspacios()
    {
        var s = Nuevo();
        s.Agregar("  Ana  ", " ana@x.com ");
        Assert.Equal(new Contacto("Ana", "ana@x.com"), Assert.Single(s.Listar()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void NombreVacio_SeRechaza(string nombre)
    {
        var s = Nuevo();
        var error = Assert.Throws<ErrorAgenda>(() => s.Agregar(nombre, "ana@x.com"));
        Assert.Equal("Datos no válidos", error.Message);
        Assert.Empty(s.Listar());
    }

    [Fact]
    public void CorreoSinArroba_SeRechaza()
    {
        var s = Nuevo();
        var error = Assert.Throws<ErrorAgenda>(() => s.Agregar("Ana", "ana.x.com"));
        Assert.Equal("Datos no válidos", error.Message);
        Assert.Empty(s.Listar());
    }

    [Fact]
    public void CorreoRepetido_SinDistinguirMayusculas_SeRechaza()
    {
        var s = Nuevo();
        s.Agregar("Ana", "ana@x.com");
        var error = Assert.Throws<ErrorAgenda>(() => s.Agregar("Otra", "ANA@X.COM"));
        Assert.Equal("Correo repetido", error.Message);
        Assert.Single(s.Listar());
    }

    [Fact]
    public void Listar_OrdenaPorNombreOrdinal()
    {
        var s = Nuevo();
        s.Agregar("Zoe", "z@x.com");
        s.Agregar("bea", "b@x.com");
        s.Agregar("Ana", "a@x.com");
        Assert.Equal(new[] { "Ana", "Zoe", "bea" }, s.Listar().Select(c => c.Nombre));
    }

    [Fact]
    public void RepositorioMemoria_ListarDevuelveCopia()
    {
        var repo = new RepositorioMemoria();
        repo.Agregar(new Contacto("Ana", "a@x.com"));
        repo.Listar().Clear();
        Assert.Single(repo.Listar());
        Assert.True(repo.ExisteCorreo("A@X.COM"));
        Assert.False(repo.ExisteCorreo("otro@x.com"));
    }
}

public sealed class ArchivoTests : IDisposable
{
    private readonly string _ruta =
        Path.Combine(Path.GetTempPath(), $"agenda-test-{Guid.NewGuid()}.txt");

    public void Dispose()
    {
        if (File.Exists(_ruta)) File.Delete(_ruta);
    }

    [Fact]
    public void ArchivoInexistente_ListaVacia()
    {
        Assert.Empty(new RepositorioArchivo(_ruta).Listar());
        Assert.False(new RepositorioArchivo(_ruta).ExisteCorreo("a@x.com"));
    }

    [Fact]
    public void Agregar_EscribeUnaLineaNombrePuntoYComaCorreo()
    {
        var repo = new RepositorioArchivo(_ruta);
        repo.Agregar(new Contacto("Ana", "a@x.com"));
        repo.Agregar(new Contacto("Zoe", "z@x.com"));
        Assert.Equal(new[] { "Ana;a@x.com", "Zoe;z@x.com" }, File.ReadAllLines(_ruta));
    }

    [Fact]
    public void NombreConPuntoYComa_SeSustituyePorComa()
    {
        var repo = new RepositorioArchivo(_ruta);
        repo.Agregar(new Contacto("Pérez; Ana", "a@x.com"));
        Assert.Equal(new Contacto("Pérez, Ana", "a@x.com"), Assert.Single(repo.Listar()));
    }

    [Fact]
    public void Persiste_EntreInstancias_YDetectaDuplicados()
    {
        new ServicioAgenda(new RepositorioArchivo(_ruta)).Agregar("Ana", "a@x.com");
        var otro = new ServicioAgenda(new RepositorioArchivo(_ruta));
        Assert.Equal(new List<Contacto> { new("Ana", "a@x.com") }, otro.Listar());
        var error = Assert.Throws<ErrorAgenda>(() => otro.Agregar("Ana2", "A@x.com"));
        Assert.Equal("Correo repetido", error.Message);
    }
}
