from reglas import ReglaSolicitante, ReglaImportePositivo, ReglaLimite
from solicitud import Solicitud

def cadena():
    primera = ReglaSolicitante()
    primera.enlazar(ReglaImportePositivo()).enlazar(ReglaLimite(1000))
    return primera

def test_solicitud_valida_pasa_toda_la_cadena():
    assert cadena().validar(Solicitud("Ana", 500)) is None

def test_falta_solicitante():
    assert cadena().validar(Solicitud(" ", 500)) == "Falta el solicitante"

def test_importe_no_positivo():
    assert cadena().validar(Solicitud("Ana", 0)) == "El importe debe ser positivo"

def test_importe_supera_limite():
    assert cadena().validar(Solicitud("Ana", 5000)) == "El importe supera el límite de 1000"

def test_la_primera_regla_que_falla_corta_la_cadena():
    assert cadena().validar(Solicitud("", -5)) == "Falta el solicitante"
