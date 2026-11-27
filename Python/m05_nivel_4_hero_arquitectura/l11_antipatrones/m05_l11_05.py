class Configuracion:
    _instancia = None

    def __new__(cls):
        if cls._instancia is None:
            cls._instancia = super().__new__(cls)
            cls._instancia.moneda = "EUR"
        return cls._instancia

class Facturador:
    def formatear(self, importe):
        return f"{importe:.2f} {Configuracion().moneda}"  # dependencia oculta

print(Facturador().formatear(5))  # 5.00 EUR
Configuracion().moneda = "USD"    # alguien, en otro sitio, cambia el valor
print(Facturador().formatear(5))  # 5.00 USD  (¡cambió sin tocar Facturador!)
