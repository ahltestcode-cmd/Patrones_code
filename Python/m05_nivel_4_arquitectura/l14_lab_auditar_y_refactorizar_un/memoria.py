from servicio import Notificador, RepositorioPedidos

class RepositorioMemoria(RepositorioPedidos):
    def __init__(self):
        self._pedidos = []

    def agregar(self, cliente, total):
        self._pedidos.append((cliente, total))

    def listar(self):
        return list(self._pedidos)

class NotificadorMemoria(Notificador):
    def __init__(self):
        self.mensajes = []

    def avisar(self, mensaje):
        self.mensajes.append(mensaje)
