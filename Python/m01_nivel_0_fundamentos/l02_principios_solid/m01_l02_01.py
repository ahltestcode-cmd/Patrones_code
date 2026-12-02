class Factura:
    def __init__(self, importes):
        self.importes = importes

    def total(self):
        return sum(self.importes)

    def imprimir(self):  # presentación mezclada con negocio
        print(f"TOTAL: {self.total()} EUR")

Factura([10, 20]).imprimir()  # TOTAL: 30 EUR
