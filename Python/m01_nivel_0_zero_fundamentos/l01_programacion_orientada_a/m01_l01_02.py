class Cuenta:
    def __init__(self, saldo):
        self._saldo = saldo

    @property
    def saldo(self):
        return self._saldo

    def retirar(self, cantidad):
        if cantidad > self._saldo:
            raise ValueError("Saldo insuficiente")
        self._saldo -= cantidad

c = Cuenta(100)
c.retirar(30)
print(c.saldo)  # 70
try:
    c.retirar(500)
except ValueError as e:
    print(e)    # Saldo insuficiente
