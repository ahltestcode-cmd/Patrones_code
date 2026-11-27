from dataclasses import dataclass

@dataclass(frozen=True)
class CuentaAbierta:
    titular: str

@dataclass(frozen=True)
class DineroDepositado:
    importe: int

@dataclass(frozen=True)
class DineroRetirado:
    importe: int

class Cuenta:
    def __init__(self):
        self.titular = ""
        self.saldo = 0

    def aplicar(self, evento):
        if isinstance(evento, CuentaAbierta):
            self.titular = evento.titular
        elif isinstance(evento, DineroDepositado):
            self.saldo += evento.importe
        elif isinstance(evento, DineroRetirado):
            self.saldo -= evento.importe

    @staticmethod
    def reconstruir(eventos):
        cuenta = Cuenta()
        for evento in eventos:
            cuenta.aplicar(evento)
        return cuenta

historial = [CuentaAbierta("Ana"), DineroDepositado(100), DineroRetirado(30)]
cuenta = Cuenta.reconstruir(historial)
print(cuenta.titular, cuenta.saldo)  # Ana 70
