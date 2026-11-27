namespace FlujosTrabajo.Tests;

public class MotorTests
{
    private static Motor Crear(decimal importe = 500, int pasos = 2)
    {
        var flujo = new Flujo("t");
        for (var i = 0; i < pasos; i++)
        {
            flujo.Agregar(new PasoAutomatico($"P{i}", "x"));
        }
        var primera = new ReglaImportePositivo();
        primera.Enlazar(new ReglaLimite(1000));
        var motor = new Motor(flujo, primera);
        motor.Iniciar(new Solicitud("Ana", importe));
        return motor;
    }

    [Fact]
    public void SolicitudInvalidaQuedaRechazadaConMotivo()
    {
        var motor = Crear(5000);
        Assert.Equal("rechazada", motor.Solicitud!.Estado);
        Assert.Contains("límite", motor.Solicitud.Motivo);
    }

    [Fact]
    public void AvanzarHastaCompletar()
    {
        var motor = Crear();
        Assert.Equal("en_curso", motor.Solicitud!.Estado);
        motor.Avanzar();
        Assert.Equal("en_curso", motor.Solicitud.Estado);
        motor.Avanzar();
        Assert.Equal("completada", motor.Solicitud.Estado);
        Assert.Equal(2, motor.Registro.Count);
    }

    [Fact]
    public void NoSeAvanzaSiEstaRechazada()
    {
        var motor = Crear(5000);
        Assert.Throws<InvalidOperationException>(() => motor.Avanzar());
    }

    [Fact]
    public void DeshacerRestauraEstadoYRegistro()
    {
        var motor = Crear();
        var historial = new Historial(motor);
        historial.Avanzar();
        historial.Avanzar();
        Assert.Equal("completada", motor.Solicitud!.Estado);
        Assert.True(historial.Deshacer());
        Assert.Equal("en_curso", motor.Solicitud.Estado);
        Assert.Single(motor.Registro);
    }

    [Fact]
    public void DeshacerVariosNivelesVuelveAlInicio()
    {
        var motor = Crear();
        var historial = new Historial(motor);
        historial.Avanzar();
        historial.Avanzar();
        historial.Deshacer();
        historial.Deshacer();
        Assert.Empty(motor.Registro);
    }

    [Fact]
    public void DeshacerSinHistorialDevuelveFalso()
    {
        Assert.False(new Historial(Crear()).Deshacer());
    }

    [Fact]
    public void AvanzarFallidoNoApilaFoto()
    {
        var historial = new Historial(Crear(5000));
        Assert.Throws<InvalidOperationException>(() => historial.Avanzar());
        Assert.False(historial.Deshacer());
    }

    [Fact]
    public void IntegracionClonarValidarAvanzarYDeshacer()
    {
        var plantilla = new Flujo("base").Agregar(new PasoAutomatico("A", "x")).Agregar(new PasoAprobacion("B", "jefe"));
        var copia = plantilla.Clonar("urgente").Agregar(new PasoAutomatico("C", "y"));
        var contador = new VisitanteContador();
        copia.Aceptar(contador);
        Assert.Equal(1, contador.Aprobaciones);
        Assert.Equal(2, contador.Automaticos);
        Assert.Equal(2, plantilla.Cantidad);

        var primera = new ReglaSolicitante();
        primera.Enlazar(new ReglaImportePositivo()).Enlazar(new ReglaLimite(1000));
        var motor = new Motor(copia, primera);
        var historial = new Historial(motor);
        motor.Iniciar(new Solicitud("Ana", 500));
        for (var i = 0; i < 3; i++)
        {
            historial.Avanzar();
        }
        Assert.Equal("completada", motor.Solicitud!.Estado);
        Assert.Equal("Ejecutar 'C' -> y", motor.Registro.Last());
        historial.Deshacer();
        Assert.Equal("en_curso", motor.Solicitud.Estado);
        Assert.Equal(2, motor.Registro.Count);

        var rechazada = new Solicitud("Luis", 5000);
        motor.Iniciar(rechazada);
        Assert.Equal("rechazada", rechazada.Estado);
        Assert.Empty(motor.Registro);
    }
}
