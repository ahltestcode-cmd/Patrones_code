import pytest
from pedidos.nucleo import (DescuentoPorcentual, Linea, Notificador, PedidoServicio,
                            RepositorioPedidos, SinDescuento)

class RepoEspia(RepositorioPedidos):
    def __init__(self):
        self.guardados = []

    def agregar(self, pedido):
        self.guardados.append(pedido)

    def listar(self):
        return list(self.guardados)

class NotificadorEspia(Notificador):
    def __init__(self):
        self.mensajes = []

    def avisar(self, mensaje):
        self.mensajes.append(mensaje)

@pytest.fixture
def montaje():
    repo = RepoEspia()
    notificador = NotificadorEspia()
    descuentos = {"normal": SinDescuento(), "vip": DescuentoPorcentual(0.90)}
    return PedidoServicio(repo, notificador, descuentos), repo, notificador

def test_sin_descuento():
    assert SinDescuento().aplicar(10.0) == 10.0

def test_descuento_porcentual():
    assert DescuentoPorcentual(0.90).aplicar(10.0) == 9.0

def test_total_vip(montaje):
    servicio, repo, _ = montaje
    pedido = servicio.crear("Ana", "vip", [Linea("lapiz", 2.5, 4)])
    assert pedido.total == 9.0
    assert repo.guardados == [pedido]

def test_avisa_una_vez(montaje):
    servicio, _, notificador = montaje
    servicio.crear("Ana", "vip", [Linea("lapiz", 2.5, 4)])
    assert notificador.mensajes == ["Pedido de Ana: 9.00"]

def test_ids_correlativos(montaje):
    servicio, _, _ = montaje
    uno = servicio.crear("Ana", "normal", [Linea("a", 1.0, 1)])
    dos = servicio.crear("Luis", "normal", [Linea("a", 1.0, 1)])
    assert (uno.id, dos.id) == (1, 2)

def test_vacio_no_guarda(montaje):
    servicio, repo, notificador = montaje
    with pytest.raises(ValueError):
        servicio.crear("Ana", "normal", [])
    assert repo.guardados == [] and notificador.mensajes == []

def test_tipo_desconocido_no_guarda(montaje):
    servicio, repo, notificador = montaje
    with pytest.raises(ValueError):
        servicio.crear("Ana", "premium", [Linea("a", 1.0, 1)])
    assert repo.guardados == [] and notificador.mensajes == []
