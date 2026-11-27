from avisos import AlertaStockBajo, Inventario, Observador

class Espia(Observador):
    def __init__(self) -> None:
        self.recibidos: list[tuple[str, int]] = []

    def actualizar(self, producto: str, cantidad: int) -> None:
        self.recibidos.append((producto, cantidad))

def test_notifica_a_todos_los_suscritos():
    inventario = Inventario()
    a, b = Espia(), Espia()
    inventario.suscribir(a)
    inventario.suscribir(b)
    inventario.establecer_stock("lapiz", 5)
    assert a.recibidos == [("lapiz", 5)]
    assert b.recibidos == [("lapiz", 5)]

def test_tras_cancelar_no_recibe_nada():
    inventario = Inventario()
    a, b = Espia(), Espia()
    inventario.suscribir(a)
    inventario.suscribir(b)
    inventario.cancelar(a)
    inventario.establecer_stock("lapiz", 5)
    assert a.recibidos == []
    assert b.recibidos == [("lapiz", 5)]

def test_alerta_solo_bajo_el_umbral():
    inventario = Inventario()
    alerta = AlertaStockBajo(umbral=3)
    inventario.suscribir(alerta)
    inventario.establecer_stock("lapiz", 10)
    inventario.establecer_stock("goma", 2)
    assert alerta.alertas == ["Stock bajo de goma: 2"]
