# Diagrama UML de clases

```mermaid
classDiagram
    class Descuento {
        <<interface>>
        +aplicar(subtotal)
    }
    class MetodoPago {
        <<interface>>
        +cobrar(importe)
    }
    class Salida {
        <<interface>>
        +mostrar(texto)
    }
    class SinDescuento
    class DescuentoCliente
    class DescuentoVolumen
    class PagoTarjeta
    class PagoEfectivo
    class SalidaConsola
    class SalidaMemoria
    class LineaPedido {
        +nombre
        +precio
        +cantidad
        +importe()
    }
    class Pedido {
        -lineas
        +agregar(linea)
        +subtotal()
    }
    class GeneradorRecibo {
        +generar(pedido, total)
    }
    class ServicioPedidos {
        -descuento
        -pago
        -generador
        -salida
        +procesar(pedido)
    }
    Descuento <|.. SinDescuento
    Descuento <|.. DescuentoCliente
    Descuento <|.. DescuentoVolumen
    MetodoPago <|.. PagoTarjeta
    MetodoPago <|.. PagoEfectivo
    Salida <|.. SalidaConsola
    Salida <|.. SalidaMemoria
    Pedido *-- "*" LineaPedido
    ServicioPedidos --> Descuento
    ServicioPedidos --> MetodoPago
    ServicioPedidos --> Salida
    ServicioPedidos --> GeneradorRecibo
    ServicioPedidos ..> Pedido
    GeneradorRecibo ..> Pedido
```

Lectura: `<|..` es implementación de interfaz, `*--` composición, `-->` asociación y `..>` dependencia.

Nota: en C# las interfaces se llaman IDescuento, IMetodoPago e ISalida.
