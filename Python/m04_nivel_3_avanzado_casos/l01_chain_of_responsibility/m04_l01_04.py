class Espia(Validador):
    def __init__(self, registro):
        super().__init__()
        self.registro = registro

    def _comprobar(self, pedido):
        self.registro.append("espia")
        return None

# Un manejador aislado:
assert ImportePositivo().validar({"importe": 0}) == "El importe debe ser positivo"
assert ImportePositivo().validar({"importe": 5}) == "OK"

# Si un eslabón corta, los siguientes NO se ejecutan:
registro = []
cadena = ImportePositivo()
cadena.enlazar(Espia(registro))
cadena.validar({"importe": 0})
assert registro == []          # el espía nunca se llamó

# Si todo pasa, el espía sí recibe la petición:
cadena.validar({"importe": 5})
assert registro == ["espia"]
print("Pruebas superadas")      # Pruebas superadas
