import pytest
from legacy import procesar

LINEAS = [("lapiz", 2.5, 4)]

def test_normal_sin_descuento(tmp_path):
    assert procesar("Ana", "normal", LINEAS, str(tmp_path / "p.txt")) == 10.0

def test_vip_10_por_ciento_y_archivo(tmp_path):
    ruta = tmp_path / "p.txt"
    assert procesar("Ana", "vip", LINEAS, str(ruta)) == 9.0
    assert ruta.read_text(encoding="utf-8") == "Ana;vip;9.00\n"

def test_empleado_20_por_ciento(tmp_path):
    assert procesar("Ana", "empleado", LINEAS, str(tmp_path / "p.txt")) == 8.0

def test_tipo_desconocido(tmp_path):
    with pytest.raises(ValueError):
        procesar("Ana", "premium", LINEAS, str(tmp_path / "p.txt"))

def test_pedido_vacio(tmp_path):
    with pytest.raises(ValueError):
        procesar("Ana", "normal", [], str(tmp_path / "p.txt"))
