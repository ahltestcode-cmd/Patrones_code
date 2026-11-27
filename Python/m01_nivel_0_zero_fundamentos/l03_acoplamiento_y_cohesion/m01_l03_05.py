class RepositorioVentas:
    def obtener(self):
        return [100, 250, 50]

class CalculadoraTotal:
    def total(self, ventas):
        return sum(ventas)

class Informe:
    def __init__(self, repositorio, calculadora, salida=print):
        self.repositorio = repositorio
        self.calculadora = calculadora
        self.salida = salida  # función que muestra el texto

    def generar(self):
        total = self.calculadora.total(self.repositorio.obtener())
        self.salida(f"Total: {total}")

Informe(RepositorioVentas(), CalculadoraTotal()).generar()  # Total: 400
