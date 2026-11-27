# Decisiones del Lab

| # | Problema | Patrón elegido | Pista del enunciado | Descartado y motivo |
|---|----------|----------------|---------------------|---------------------|
| 1 | Descuentos en un carrito | Strategy | Reglas intercambiables, una nueva cada mes, cambio en ejecución | Un `if` por regla: obliga a editar el carrito cada vez (principio O) |
| 2 | Sensor antiguo | Adapter | Clase del proveedor que no se puede modificar y con otra interfaz | Modificar la clase: no es posible, no es nuestra |
| 3 | Avisos de inventario | Observer | Varios interesados que el emisor no debe conocer; altas y bajas en vivo | Que el inventario llame a cada interesado: acopla emisor y receptores |
| 4 | Correos con muchas opciones | Builder | Muchos parámetros, ilegibles; no deben existir correos inválidos | Constructor largo: ilegible y no valida; Singleton/Factory Method: nadie pide instancia única ni subclases que decidan la clase |

## Contrapartidas

- Strategy: más clases pequeñas y un cliente que debe elegir la estrategia.
- Adapter: una clase y una indirección extra.
- Observer: hay que cancelar suscripciones para evitar fugas y el orden de aviso no debe importar.
- Builder: una clase más; con pocos parámetros bastarían argumentos con nombre.
