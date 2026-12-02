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

evento = DineroDepositado(100)
print(evento)  # DineroDepositado(importe=100)
try:
    evento.importe = 5
except Exception as e:
    print(type(e).__name__)  # FrozenInstanceError
