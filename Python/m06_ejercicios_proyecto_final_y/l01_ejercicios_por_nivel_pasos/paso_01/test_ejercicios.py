import math

import pytest

from nivel0 import Circulo, Rectangulo, area_total

def test_area_rectangulo():
    assert Rectangulo(2, 3).area() == 6

def test_area_total_mezcla():
    total = area_total([Rectangulo(2, 3), Circulo(1)])
    assert total == pytest.approx(6 + math.pi)

def test_medida_negativa_falla():
    with pytest.raises(ValueError):
        Rectangulo(-1, 2)
