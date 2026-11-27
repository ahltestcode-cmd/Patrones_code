from flujo import Flujo
from motor import Historial, Motor
from pasos import PasoAprobacion, PasoAutomatico, VisitanteContador
from reglas import ReglaImportePositivo, ReglaLimite, ReglaSolicitante
from solicitud import Solicitud

plantilla = (
    Flujo("Gasto estándar")
    .agregar(PasoAutomatico("Registrar", "guardar en base"))
    .agregar(PasoAprobacion("Revisar", "jefe de equipo"))
    .agregar(PasoAprobacion("Aprobar", "finanzas"))
)
copia = plantilla.clonar("Gasto urgente").agregar(PasoAutomatico("Avisar", "enviar correo"))
print(f"Plantilla: {len(plantilla)} pasos | Copia: {len(copia)} pasos")

contador = VisitanteContador()
copia.aceptar(contador)
print(f"Aprobaciones: {contador.aprobaciones} | Automáticos: {contador.automaticos}")
print(f"Último paso: {next(copia.inverso()).nombre}")

primera = ReglaSolicitante()
primera.enlazar(ReglaImportePositivo()).enlazar(ReglaLimite(1000))
motor = Motor(copia, primera)
historial = Historial(motor)

motor.iniciar(Solicitud("Ana", 500))
print(f"Estado inicial: {motor.solicitud.estado}")
historial.avanzar()
historial.avanzar()
for linea in motor.registro:
    print(f"- {linea}")
historial.deshacer()
print(f"Tras deshacer: {len(motor.registro)} pasos registrados")

rechazada = Solicitud("Luis", 5000)
motor.iniciar(rechazada)
print(f"{rechazada.estado}: {rechazada.motivo}")
