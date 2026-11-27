import math

import pytest

from nivel0 import Circulo, Rectangulo, area_total
from nivel1 import Envio, EnvioEstandar, EnvioExpress, Recogida
from nivel2 import Corchetes, Exclamacion, TextoSimple
from nivel3 import ContieneDigito, LongitudMinima, SinEspacios
from nivel4 import RepositorioMemoria, ServicioTareas

def cadena():
    return LongitudMinima(6, ContieneDigito(SinEspacios()))

def test_area_rectangulo():
    assert Rectangulo(2, 3).area() == 6

def test_area_total_mezcla():
    total = area_total([Rectangulo(2, 3), Circulo(1)])
    assert total == pytest.approx(6 + math.pi)

def test_medida_negativa_falla():
    with pytest.raises(ValueError):
        Rectangulo(-1, 2)

def test_costes_por_estrategia():
    assert EnvioEstandar().coste(4) == 5.0
    assert EnvioExpress().coste(4) == 12.0
    assert Recogida().coste(4) == 0.0

def test_cambiar_estrategia_en_ejecucion():
    envio = Envio(EnvioEstandar())
    assert envio.coste(4) == 5.0
    envio.cambiar(EnvioExpress())
    assert envio.coste(4) == 12.0

def test_apilar_en_un_orden():
    texto = Exclamacion(Corchetes(TextoSimple("hola")))
    assert texto.render() == "[hola]!"

def test_orden_inverso_cambia_resultado():
    texto = Corchetes(Exclamacion(TextoSimple("hola")))
    assert texto.render() == "[hola!]"

def test_contrasena_valida():
    assert cadena().validar("abcdef1") is None

def test_se_detiene_en_el_primer_error():
    assert cadena().validar("abc") == "Mínimo 6 caracteres"

def test_cada_eslabon_aporta_su_error():
    assert cadena().validar("abcdefg") == "Falta un dígito"
    assert cadena().validar("abc def1") == "No debe tener espacios"

def test_crear_y_listar():
    servicio = ServicioTareas(RepositorioMemoria())
    servicio.crear("a")
    servicio.crear("b")
    assert [t.titulo for t in servicio.pendientes()] == ["a", "b"]

def test_completar_quita_de_pendientes():
    servicio = ServicioTareas(RepositorioMemoria())
    servicio.crear("a")
    servicio.crear("b")
    servicio.completar(1)
    assert [t.titulo for t in servicio.pendientes()] == ["b"]

def test_completar_inexistente_falla():
    servicio = ServicioTareas(RepositorioMemoria())
    with pytest.raises(KeyError):
        servicio.completar(9)
