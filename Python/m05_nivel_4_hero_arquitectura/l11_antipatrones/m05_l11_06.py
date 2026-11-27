class Configuracion:
    def __init__(self, moneda):
        self.moneda = moneda

class Facturador:
    def __init__(self, config):
        self._config = config

    def formatear(self, importe):
        return f"{importe:.2f} {self._config.moneda}"

print(Facturador(Configuracion("EUR")).formatear(5))  # 5.00 EUR
print(Facturador(Configuracion("USD")).formatear(5))  # 5.00 USD
