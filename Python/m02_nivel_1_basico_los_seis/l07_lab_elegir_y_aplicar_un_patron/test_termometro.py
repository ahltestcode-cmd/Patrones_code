import pytest

from termometro import AdaptadorSensorLegado, SensorLegado, Termometro

def celsius_de(fahrenheit: float) -> float:
    termometro: Termometro = AdaptadorSensorLegado(SensorLegado(fahrenheit))
    return termometro.grados_celsius()

def test_punto_de_ebullicion():
    assert celsius_de(212) == pytest.approx(100)

def test_punto_de_congelacion():
    assert celsius_de(32) == pytest.approx(0)

def test_coinciden_las_dos_escalas():
    assert celsius_de(-40) == pytest.approx(-40)
