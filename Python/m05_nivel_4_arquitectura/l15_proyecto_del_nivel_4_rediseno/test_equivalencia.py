import pytest
from legacy import procesar
from main import construir_servicio
from pedidos.nucleo import Linea

CASOS = [
    ("Ana", "vip", [("lapiz", 2.5, 4)]),
    ("Luis", "empleado", [("cuaderno", 3.2, 3), ("goma", 0.5, 2)]),
    ("Eva", "normal", [("regla", 1.99, 3)]),
]

@pytest.mark.parametrize("cliente,tipo,lineas", CASOS)
def test_nuevo_igual_que_heredado(tmp_path, cliente, tipo, lineas):
    vieja = tmp_path / "vieja.txt"
    nueva = tmp_path / "nueva.txt"
    esperado = procesar(cliente, tipo, lineas, str(vieja))
    pedido = construir_servicio(str(nueva)).crear(cliente, tipo, [Linea(*datos) for datos in lineas])
    assert pedido.total == esperado
    assert nueva.read_text(encoding="utf-8") == vieja.read_text(encoding="utf-8")

def test_ambos_fallan_con_tipo_desconocido(tmp_path):
    with pytest.raises(ValueError):
        procesar("Ana", "premium", [("a", 1.0, 1)], str(tmp_path / "v.txt"))
    with pytest.raises(ValueError):
        construir_servicio(str(tmp_path / "n.txt")).crear("Ana", "premium", [Linea("a", 1.0, 1)])
