class CuentaBancaria:
    def __init__(self):
        self._saldo = 0.0  # - saldo (privado por convención)

    def depositar(self, monto):  # + depositar
        self._saldo += monto

    def obtener_saldo(self):  # + obtener_saldo
        return self._saldo

cuenta = CuentaBancaria()
cuenta.depositar(50)
print(cuenta.obtener_saldo())  # 50.0
