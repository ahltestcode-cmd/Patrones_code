from dataclasses import dataclass

@dataclass(frozen=True)
class DineroDepositado:
    importe: int

@dataclass(frozen=True)
class DineroRetirado:
    importe: int

class AlmacenEventos:
    def __init__(self):
        self._flujos = {}

    def agregar(self, id_cuenta, eventos):
        self._flujos.setdefault(id_cuenta, []).extend(eventos)

    def leer(self, id_cuenta):
        return list(self._flujos.get(id_cuenta, []))

class Cuenta:
    def __init__(self):
        self.saldo = 0
        self.pendientes = []

    def aplicar(self, evento):
        if isinstance(evento, DineroDepositado):
            self.saldo += evento.importe
        elif isinstance(evento, DineroRetirado):
            self.saldo -= evento.importe

    def depositar(self, importe):
        evento = DineroDepositado(importe)
        self.aplicar(evento)
        self.pendientes.append(evento)

    def retirar(self, importe):
        if importe > self.saldo:
            raise ValueError("Saldo insuficiente")
        evento = DineroRetirado(importe)
        self.aplicar(evento)
        self.pendientes.append(evento)

class ServicioCuentas:
    def __init__(self, almacen):
        self._almacen = almacen

    def _cargar(self, id_cuenta):
        cuenta = Cuenta()
        for evento in self._almacen.leer(id_cuenta):
            cuenta.aplicar(evento)
        return cuenta

    def depositar(self, id_cuenta, importe):
        cuenta = self._cargar(id_cuenta)
        cuenta.depositar(importe)
        self._almacen.agregar(id_cuenta, cuenta.pendientes)

    def retirar(self, id_cuenta, importe):
        cuenta = self._cargar(id_cuenta)
        cuenta.retirar(importe)
        self._almacen.agregar(id_cuenta, cuenta.pendientes)

    def saldo(self, id_cuenta):
        return self._cargar(id_cuenta).saldo

servicio = ServicioCuentas(AlmacenEventos())
servicio.depositar("A1", 100)
servicio.retirar("A1", 30)
print(servicio.saldo("A1"))  # 70
print(servicio.saldo("B2"))  # 0
