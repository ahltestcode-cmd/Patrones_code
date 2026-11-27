class Factura:
    def __init__(self, importes):
        self.importes = importes

    def total(self):
        return sum(self.importes)

class ImpresorFactura:
    def imprimir(self, factura):
        print(f"TOTAL: {factura.total()} EUR")

ImpresorFactura().imprimir(Factura([10, 20]))  # TOTAL: 30 EUR
