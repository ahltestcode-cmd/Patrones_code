# Diagrama de clases final

```mermaid
classDiagram
    class Descuento {
        <<interface>>
        +aplicar(total)
    }
    class SinDescuento
    class DescuentoVip
    class DescuentoEmpleado
    class Salida {
        <<interface>>
        +escribir(texto)
    }
    class SalidaConsola
    class SalidaMemoria
    class CalculadoraTotal {
        +calcular(lineas, tipo_cliente)
    }
    class GestorFacturas {
        +procesar(lineas, tipo_cliente)
    }
    Descuento <|.. SinDescuento
    Descuento <|.. DescuentoVip
    Descuento <|.. DescuentoEmpleado
    Salida <|.. SalidaConsola
    Salida <|.. SalidaMemoria
    CalculadoraTotal --> "*" Descuento
    GestorFacturas --> CalculadoraTotal
    GestorFacturas --> Salida
```

| Principio | Dónde se ve |
|-----------|-------------|
| S | Calculadora calcula, Gestor coordina, Salida entrega |
| O | Nuevo descuento = nueva clase que implementa Descuento |
| D | Gestor y Calculadora dependen de interfaces recibidas por constructor |
