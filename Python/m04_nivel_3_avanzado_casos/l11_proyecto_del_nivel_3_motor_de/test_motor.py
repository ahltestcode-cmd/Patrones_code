import pytest

from flujo import Flujo
from motor import Motor, Historial
from pasos import PasoAprobacion, PasoAutomatico, VisitanteContador
from reglas import ReglaImportePositivo, ReglaLimite, ReglaSolicitante
from solicitud import Solicitud

def crear(importe=500, pasos=2):
    flujo = Flujo("t")
    for i in range(pasos):
        flujo.agregar(PasoAutomatico(f"P{i}", "x"))
    primera = ReglaImportePositivo()
    primera.enlazar(ReglaLimite(1000))
    motor = Motor(flujo, primera)
    motor.iniciar(Solicitud("Ana", importe))
    return motor

def test_solicitud_invalida_queda_rechazada_con_motivo():
    motor = crear(5000)
    assert motor.solicitud.estado == "rechazada"
    assert "límite" in motor.solicitud.motivo

def test_avanzar_hasta_completar():
    motor = crear()
    assert motor.solicitud.estado == "en_curso"
    motor.avanzar()
    assert motor.solicitud.estado == "en_curso"
    motor.avanzar()
    assert motor.solicitud.estado == "completada"
    assert len(motor.registro) == 2

def test_no_se_avanza_si_esta_rechazada():
    motor = crear(5000)
    with pytest.raises(ValueError):
        motor.avanzar()

def test_deshacer_restaura_estado_y_registro():
    motor = crear()
    historial = Historial(motor)
    historial.avanzar()
    historial.avanzar()
    assert motor.solicitud.estado == "completada"
    assert historial.deshacer() is True
    assert motor.solicitud.estado == "en_curso"
    assert len(motor.registro) == 1

def test_deshacer_varios_niveles_vuelve_al_inicio():
    motor = crear()
    historial = Historial(motor)
    historial.avanzar()
    historial.avanzar()
    historial.deshacer()
    historial.deshacer()
    assert motor.registro == []

def test_deshacer_sin_historial_devuelve_falso():
    assert Historial(crear()).deshacer() is False

def test_avanzar_fallido_no_apila_foto():
    motor = crear(5000)
    historial = Historial(motor)
    with pytest.raises(ValueError):
        historial.avanzar()
    assert historial.deshacer() is False

def test_integracion_clonar_validar_avanzar_y_deshacer():
    plantilla = Flujo("base").agregar(PasoAutomatico("A", "x")).agregar(PasoAprobacion("B", "jefe"))
    copia = plantilla.clonar("urgente").agregar(PasoAutomatico("C", "y"))
    contador = VisitanteContador()
    copia.aceptar(contador)
    assert (contador.aprobaciones, contador.automaticos) == (1, 2)
    assert len(plantilla) == 2

    primera = ReglaSolicitante()
    primera.enlazar(ReglaImportePositivo()).enlazar(ReglaLimite(1000))
    motor = Motor(copia, primera)
    historial = Historial(motor)
    motor.iniciar(Solicitud("Ana", 500))
    for _ in range(3):
        historial.avanzar()
    assert motor.solicitud.estado == "completada"
    assert motor.registro[-1] == "Ejecutar 'C' -> y"
    historial.deshacer()
    assert motor.solicitud.estado == "en_curso"
    assert len(motor.registro) == 2

    rechazada = Solicitud("Luis", 5000)
    motor.iniciar(rechazada)
    assert rechazada.estado == "rechazada"
    assert motor.registro == []
