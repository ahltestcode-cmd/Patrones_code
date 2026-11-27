from abc import ABC, abstractmethod

class Manejador(ABC):
    def __init__(self):
        self._siguiente = None

    def establecer_siguiente(self, siguiente):
        self._siguiente = siguiente
        return siguiente  # permite encadenar: a.establecer_siguiente(b).establecer_siguiente(c)

    @abstractmethod
    def manejar(self, gravedad):
        ...

    def _pasar(self, gravedad):
        if self._siguiente is None:
            return "Sin manejador: escalar a dirección"
        return self._siguiente.manejar(gravedad)

class Chatbot(Manejador):
    def manejar(self, gravedad):
        if gravedad <= 1:
            return "Nivel 1: resuelto por el chatbot"
        return self._pasar(gravedad)

class Tecnico(Manejador):
    def manejar(self, gravedad):
        if gravedad <= 3:
            return "Nivel 2: resuelto por un técnico"
        return self._pasar(gravedad)

class Ingeniero(Manejador):
    def manejar(self, gravedad):
        if gravedad <= 5:
            return "Nivel 3: resuelto por un ingeniero"
        return self._pasar(gravedad)

chatbot = Chatbot()
chatbot.establecer_siguiente(Tecnico()).establecer_siguiente(Ingeniero())

print(chatbot.manejar(1))  # Nivel 1: resuelto por el chatbot
print(chatbot.manejar(3))  # Nivel 2: resuelto por un técnico
print(chatbot.manejar(5))  # Nivel 3: resuelto por un ingeniero
print(chatbot.manejar(9))  # Sin manejador: escalar a dirección
