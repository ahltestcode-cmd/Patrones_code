from abc import ABC, abstractmethod

class LineaPedido:
    def __init__(self, nombre, precio, cantidad):
        if precio < 0:
            raise ValueError("El precio no puede ser negativo")
        if cantidad <= 0:
            raise ValueError("La cantidad debe ser mayor que cero")
        self.nombre = nombre
        self.precio = precio
        self.cantidad = cantidad

    @property
    def importe(self):
        return self.precio * self.cantidad

class Pedido:
    def __init__(self):
        self._lineas = []

    def agregar(self, linea):
        self._lineas.append(linea)

    @property
    def lineas(self):
        return tuple(self._lineas)

    @property
    def subtotal(self):
        return sum(l.importe for l in self._lineas)

class Descuento(ABC):
    @abstractmethod
    def aplicar(self, subtotal):
        ...

class SinDescuento(Descuento):
    def aplicar(self, subtotal):
        return subtotal

class DescuentoCliente(Descuento):
    def aplicar(self, subtotal):
        return subtotal * 0.9

class DescuentoVolumen(Descuento):
    def aplicar(self, subtotal):
        return subtotal - 20 if subtotal > 100 else subtotal

class MetodoPago(ABC):
    @abstractmethod
    def cobrar(self, importe):
        ...

class PagoTarjeta(MetodoPago):
    def cobrar(self, importe):
        return f"Cobrado con tarjeta: {importe:.2f}"

class PagoEfectivo(MetodoPago):
    def cobrar(self, importe):
        return f"Cobrado en efectivo: {importe:.2f}"

class GeneradorRecibo:
    def generar(self, pedido, total):
        filas = [f"{l.cantidad} x {l.nombre}: {l.importe:.2f}" for l in pedido.lineas]
        filas.append(f"Total: {total:.2f}")
        return "\n".join(filas)

class Salida(ABC):
    @abstractmethod
    def mostrar(self, texto):
        ...

class SalidaConsola(Salida):
    def mostrar(self, texto):
        print(texto)

class SalidaMemoria(Salida):
    def __init__(self):
        self.mensajes = []

    def mostrar(self, texto):
        self.mensajes.append(texto)

class ServicioPedidos:
    def __init__(self, descuento, pago, generador, salida):
        self._descuento = descuento
        self._pago = pago
        self._generador = generador
        self._salida = salida

    def procesar(self, pedido):
        total = self._descuento.aplicar(pedido.subtotal)
        self._salida.mostrar(self._pago.cobrar(total))
        self._salida.mostrar(self._generador.generar(pedido, total))
        return total
