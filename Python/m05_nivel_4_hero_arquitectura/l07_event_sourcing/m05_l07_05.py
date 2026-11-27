from dataclasses import dataclass

@dataclass(frozen=True)
class DineroDepositado:
    importe: int

@dataclass(frozen=True)
class DineroRetirado:
    importe: int

def proyectar_resumen(eventos):
    resumen = {"depositado": 0, "movimientos": 0}
    for evento in eventos:
        resumen["movimientos"] += 1
        if isinstance(evento, DineroDepositado):
            resumen["depositado"] += evento.importe
    return resumen

historial = [DineroDepositado(100), DineroRetirado(30), DineroDepositado(50)]
print(proyectar_resumen(historial))  # {'depositado': 150, 'movimientos': 3}
