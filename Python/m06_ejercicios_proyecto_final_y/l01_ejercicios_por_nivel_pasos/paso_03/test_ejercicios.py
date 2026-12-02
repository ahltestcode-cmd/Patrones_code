import math

import pytest

from nivel0 import Circulo, Rectangulo, area_total
from nivel1 import Envio, EnvioEstandar, EnvioExpress, Recogida
from nivel2 import Corchetes, Exclamacion, TextoSimple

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
