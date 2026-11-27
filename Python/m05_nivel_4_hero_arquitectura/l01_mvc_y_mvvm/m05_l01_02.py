class ModeloContador:
    LIMITE = 3

    def __init__(self):
        self._valor = 0
        self._observadores = []

    @property
    def valor(self):
        return self._valor

    def suscribir(self, observador):
        self._observadores.append(observador)

    def incrementar(self):
        if self._valor < self.LIMITE:
            self._valor += 1
            for o in list(self._observadores):
                o.actualizar(self)

class VistaConsola:
    def actualizar(self, modelo):
        print(f"Valor: {modelo.valor}")

class ControladorContador:
    def __init__(self, modelo):
        self._modelo = modelo

    def al_pulsar_mas(self):
        self._modelo.incrementar()

modelo = ModeloContador()
modelo.suscribir(VistaConsola())
controlador = ControladorContador(modelo)
for _ in range(5):
    controlador.al_pulsar_mas()
# Valor: 1
# Valor: 2
# Valor: 3   (y nada más: el modelo no cambia ni avisa)
