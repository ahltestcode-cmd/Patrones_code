from abc import ABC, abstractmethod

class RepositorioPedidos(ABC):
    @abstractmethod
    def agregar(self, cliente, total):
        """Guarda un pedido."""

    @abstractmethod
    def listar(self):
        """Devuelve una copia de la lista de pedidos (cliente, total)."""

class Notificador(ABC):
    @abstractmethod
    def avisar(self, mensaje):
        """Envía un aviso."""

class ServicioPedidos:
    def __init__(self, politicas, repositorio, notificador):
        self._politicas = politicas
        self._repositorio = repositorio
        self._notificador = notificador

    def procesar(self, cliente, importe):
        if importe <= 0:
            raise ValueError("importe invalido")
        politica = self._politicas.get(cliente)
        if politica is None:
            raise ValueError("cliente desconocido")
        total = round(importe * (1 - politica.descuento(importe)), 2)
        self._repositorio.agregar(cliente, total)
        self._notificador.avisar(f"Pedido de {cliente}: {total:.2f}")
        return total
