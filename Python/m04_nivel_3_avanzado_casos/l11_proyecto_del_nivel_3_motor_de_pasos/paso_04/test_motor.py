import pytest

from flujo import Flujo
from motor import Motor
from pasos import PasoAutomatico
from reglas import ReglaImportePositivo, ReglaLimite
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
