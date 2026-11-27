# Decisiones de diseño

## Diagnóstico del código heredado

- GestorPedidos calcula el total Y aplica descuentos Y cobra Y imprime el recibo: 4 razones de cambio (viola S).
- Añadir un descuento o un pago obliga a editar la cadena if/elif (viola O).
- Usa print directamente y no hay forma de sustituir nada en pruebas (viola D).
- Las líneas son tuplas sin validación: el estado no está protegido (falta encapsulación).
- Para añadir «bizum» hay que editar GestorPedidos: 1 clase, pero con riesgo de romper descuentos y recibo.

## Después del rediseño

| Principio / idea | Dónde se aplica |
|---|---|
| Encapsulación | LineaPedido valida al crearse; Pedido guarda sus líneas en un campo privado y expone una vista de solo lectura |
| S (una razón de cambio) | Pedido (datos), Descuento (precio), MetodoPago (cobro), GeneradorRecibo (texto), Salida (mostrar) |
| O (abierto/cerrado) | Un descuento o pago nuevo es una clase nueva; la prueba de extensión lo demuestra |
| L (sustitución) | Cualquier Descuento o MetodoPago puede sustituir a otro en el servicio sin romperlo |
| I (interfaces pequeñas) | Cada contrato tiene un único método |
| D (inversión de dependencias) | ServicioPedidos recibe abstracciones por constructor y no crea clases concretas |
| Bajo acoplamiento | El único sitio con clases concretas es main / Program y las pruebas |
| Alta cohesión | Cada clase se describe sin «y» |

## Contrapartida

Pasamos de 1 clase a 13 piezas por lenguaje. Para un sistema que nunca cambiara sería excesivo; aquí compensa porque los descuentos y pagos cambian a menudo.
