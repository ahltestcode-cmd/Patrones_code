import os
from pedidos.nucleo import Notificador, Pedido, RepositorioPedidos

class RepositorioMemoria(RepositorioPedidos):
    def __init__(self):
        self._pedidos = []

    def agregar(self, pedido):
        self._pedidos.append(pedido)

    def listar(self):
        return list(self._pedidos)

class RepositorioArchivo(RepositorioPedidos):
    def __init__(self, ruta):
        self._ruta = ruta

    def agregar(self, pedido):
        with open(self._ruta, "a", encoding="utf-8") as f:
            f.write(f"{pedido.cliente};{pedido.tipo};{pedido.total:.2f}\n")

    def listar(self):
        if not os.path.exists(self._ruta):
            return []
        with open(self._ruta, encoding="utf-8") as f:
            lineas = [linea for linea in f.read().splitlines() if linea]
        pedidos = []
        for posicion, linea in enumerate(lineas, start=1):
            cliente, tipo, total = linea.split(";")
            pedidos.append(Pedido(posicion, cliente, tipo, float(total)))
        return pedidos

class NotificadorConsola(Notificador):
    def avisar(self, mensaje):
        print(mensaje)
