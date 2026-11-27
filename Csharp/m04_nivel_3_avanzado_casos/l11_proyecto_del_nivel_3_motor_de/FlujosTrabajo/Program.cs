using FlujosTrabajo;

var plantilla = new Flujo("Gasto estándar")
    .Agregar(new PasoAutomatico("Registrar", "guardar en base"))
    .Agregar(new PasoAprobacion("Revisar", "jefe de equipo"))
    .Agregar(new PasoAprobacion("Aprobar", "finanzas"));
var copia = plantilla.Clonar("Gasto urgente").Agregar(new PasoAutomatico("Avisar", "enviar correo"));
Console.WriteLine($"Plantilla: {plantilla.Cantidad} pasos | Copia: {copia.Cantidad} pasos");

var contador = new VisitanteContador();
copia.Aceptar(contador);
Console.WriteLine($"Aprobaciones: {contador.Aprobaciones} | Automáticos: {contador.Automaticos}");
Console.WriteLine($"Último paso: {copia.Inverso().First().Nombre}");

var primera = new ReglaSolicitante();
primera.Enlazar(new ReglaImportePositivo()).Enlazar(new ReglaLimite(1000));
var motor = new Motor(copia, primera);
var historial = new Historial(motor);

motor.Iniciar(new Solicitud("Ana", 500));
Console.WriteLine($"Estado inicial: {motor.Solicitud!.Estado}");
historial.Avanzar();
historial.Avanzar();
foreach (var linea in motor.Registro)
{
    Console.WriteLine($"- {linea}");
}
historial.Deshacer();
Console.WriteLine($"Tras deshacer: {motor.Registro.Count} pasos registrados");

var rechazada = new Solicitud("Luis", 5000);
motor.Iniciar(rechazada);
Console.WriteLine($"{rechazada.Estado}: {rechazada.Motivo}");
