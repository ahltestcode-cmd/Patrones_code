class Contador:                      # modelo: solo reglas
    def __init__(self):
        self.valor = 0

    def incrementar(self):
        if self.valor < 3:
            self.valor += 1

class VistaModeloContador:
    def __init__(self, modelo):
        self._modelo = modelo
        self._suscriptores = []

    @property
    def texto(self):                 # dato listo para mostrar
        return f"Valor: {self._modelo.valor}"

    def enlazar(self, funcion):      # binding manual
        self._suscriptores.append(funcion)

    def incrementar(self):           # comando que invoca la vista
        self._modelo.incrementar()
        for f in list(self._suscriptores):
            f()

vm = VistaModeloContador(Contador())
vm.enlazar(lambda: print(vm.texto))  # la "vista" es solo esta función
vm.incrementar()  # Valor: 1
vm.incrementar()  # Valor: 2
