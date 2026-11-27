namespace FlujosTrabajo.Tests;

public class PasosTests
{
    [Fact]
    public void DescripcionDeAprobacion()
    {
        var paso = new PasoAprobacion("Revisar", "jefe");
        Assert.Equal("Aprobar 'Revisar' (jefe)", paso.Aceptar(new VisitanteDescripcion()));
    }

    [Fact]
    public void DescripcionDeAutomatico()
    {
        var paso = new PasoAutomatico("Registrar", "guardar");
        Assert.Equal("Ejecutar 'Registrar' -> guardar", paso.Aceptar(new VisitanteDescripcion()));
    }

    [Fact]
    public void ContadorCuentaCadaTipo()
    {
        Paso[] pasos = { new PasoAutomatico("A", "x"), new PasoAprobacion("B", "r"), new PasoAprobacion("C", "r") };
        var contador = new VisitanteContador();
        foreach (var paso in pasos)
        {
            paso.Aceptar(contador);
        }
        Assert.Equal(2, contador.Aprobaciones);
        Assert.Equal(1, contador.Automaticos);
    }
}
