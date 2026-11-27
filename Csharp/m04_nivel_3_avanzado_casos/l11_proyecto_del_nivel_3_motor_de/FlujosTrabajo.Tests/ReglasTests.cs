namespace FlujosTrabajo.Tests;

public class ReglasTests
{
    private static Regla Cadena()
    {
        var primera = new ReglaSolicitante();
        primera.Enlazar(new ReglaImportePositivo()).Enlazar(new ReglaLimite(1000));
        return primera;
    }

    [Fact]
    public void SolicitudValidaPasaToda()
    {
        Assert.Null(Cadena().Validar(new Solicitud("Ana", 500)));
    }

    [Fact]
    public void FaltaSolicitante()
    {
        Assert.Equal("Falta el solicitante", Cadena().Validar(new Solicitud(" ", 500)));
    }

    [Fact]
    public void ImporteNoPositivo()
    {
        Assert.Equal("El importe debe ser positivo", Cadena().Validar(new Solicitud("Ana", 0)));
    }

    [Fact]
    public void ImporteSuperaLimite()
    {
        Assert.Equal("El importe supera el límite de 1000", Cadena().Validar(new Solicitud("Ana", 5000)));
    }

    [Fact]
    public void LaPrimeraQueFallaCorta()
    {
        Assert.Equal("Falta el solicitante", Cadena().Validar(new Solicitud("", -5)));
    }
}
