from dataclasses import dataclass

@dataclass(frozen=True)
class DineroDepositado:
    importe: int

@dataclass(frozen=True)
class DineroRetirado:
    importe: int

class Cuenta:
    def __init__(self):
        self.saldo = 0
        self.pendientes = []

    def aplicar(self, evento):
        if isinstance(evento, DineroDepositado):
            self.saldo += evento.importe
        elif isinstance(evento, DineroRetirado):
            self.saldo -= evento.importe

    def _registrar(self, evento):
        self.aplicar(evento)
        self.pendientes.append(evento)

    def depositar(self, importe):
        if importe <= 0:
            raise ValueError("El importe debe ser positivo")
        self._registrar(DineroDepositado(importe))

    def retirar(self, importe):
        if importe > self.saldo:
            raise ValueError("Saldo insuficiente")
        self._registrar(DineroRetirado(importe))

cuenta = Cuenta()
cuenta.depositar(100)
cuenta.retirar(30)
try:
    cuenta.retirar(500)
except ValueError as e:
    print(e)  # Saldo insuficiente
print(cuenta.saldo)  # 70
print(len(cuenta.pendientes))  # 2
