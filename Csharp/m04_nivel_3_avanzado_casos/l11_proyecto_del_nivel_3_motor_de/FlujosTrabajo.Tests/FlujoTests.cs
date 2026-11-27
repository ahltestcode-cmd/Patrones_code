namespace FlujosTrabajo.Tests;

public class FlujoTests
{
    private static Flujo Plantilla() =>
        new Flujo("base").Agregar(new PasoAutomatico("A", "x")).Agregar(new PasoAprobacion("B", "jefe"));

    [Fact]
    public void RecorreEnOrden()
    {
        Assert.Equal(new[] { "A", "B" }, Plantilla().Select(p => p.Nombre).ToArray());
    }

    [Fact]
    public void RecorreEnInverso()
    {
        Assert.Equal(new[] { "B", "A" }, Plantilla().Inverso().Select(p => p.Nombre).ToArray());
    }

    [Fact]
    public void DosRecorridosSonIndependientes()
    {
        var flujo = Plantilla();
        using var primero = flujo.GetEnumerator();
        using var segundo = flujo.GetEnumerator();
        primero.MoveNext();
        segundo.MoveNext();
        primero.MoveNext();
        Assert.Equal("B", primero.Current.Nombre);
        Assert.Equal("A", segundo.Current.Nombre);
    }

    [Fact]
    public void AceptarEntregaCadaPasoAlVisitante()
    {
        var textos = Plantilla().Aceptar(new VisitanteDescripcion());
        Assert.Equal(new[] { "Ejecutar 'A' -> x", "Aprobar 'B' (jefe)" }, textos.ToArray());
    }

    [Fact]
    public void ClonEsIndependienteDeLaPlantilla()
    {
        var original = Plantilla();
        var copia = original.Clonar("urgente").Agregar(new PasoAutomatico("C", "y"));
        Assert.Equal(2, original.Cantidad);
        Assert.Equal(3, copia.Cantidad);
        Assert.Equal("urgente", copia.Nombre);
        Assert.Equal("base", original.Nombre);
    }
}
