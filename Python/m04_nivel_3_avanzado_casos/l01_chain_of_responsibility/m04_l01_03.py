class Validador:
    def __init__(self):
        self._siguiente = None

    def enlazar(self, siguiente):
        self._siguiente = siguiente
        return siguiente

    def validar(self, pedido):
        error = self._comprobar(pedido)
        if error:
            return error          # corta la cadena
        if self._siguiente:
            return self._siguiente.validar(pedido)
        return "OK"               # fin de la cadena sin errores

    def _comprobar(self, pedido):
        return None               # por defecto, el paso no se queja

class ClienteInformado(Validador):
    def _comprobar(self, pedido):
        if not pedido.get("cliente"):
            return "Falta el cliente"

class ImportePositivo(Validador):
    def _comprobar(self, pedido):
        if pedido.get("importe", 0) <= 0:
            return "El importe debe ser positivo"

class HayStock(Validador):
    def _comprobar(self, pedido):
        if pedido.get("cantidad", 0) > 10:
            return "No hay stock suficiente"

cadena = ClienteInformado()
cadena.enlazar(ImportePositivo()).enlazar(HayStock())

print(cadena.validar({"cliente": "Ana", "importe": 50, "cantidad": 2}))  # OK
print(cadena.validar({"cliente": "", "importe": 50, "cantidad": 2}))     # Falta el cliente
print(cadena.validar({"cliente": "Ana", "importe": 0, "cantidad": 2}))   # El importe debe ser positivo
print(cadena.validar({"cliente": "Ana", "importe": 50, "cantidad": 99})) # No hay stock suficiente
