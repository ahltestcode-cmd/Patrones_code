# Rediseño del sistema de pedidos: documento de decisiones

## 1. Diagnóstico del sistema heredado

La función `procesar` mezclaba cuatro responsabilidades: calcular, decidir el descuento, guardar en archivo y mostrar por consola.

- Olor 1: función con demasiadas responsabilidades (God Object en miniatura).
- Olor 2: cadena de `if/elif` por tipo de cliente; cada tipo nuevo obliga a editar la función.
- Olor 3: dependencias ocultas (archivo y consola) que impiden probar el cálculo sin tocar el disco.

## 2. Arquitectura elegida

    [ Raíz de composición: main.py / Composicion.cs ]
                       |  crea y conecta
                       v
    Adaptador de entrada --> [ NÚCLEO ]
    (demo / consola)        PedidoServicio --usa--> Descuento (Strategy)
                                  |
                    puertos de salida (interfaces del núcleo)
                       |                         |
             RepositorioPedidos             Notificador
               ^            ^                    ^
      RepositorioMemoria  RepositorioArchivo  NotificadorConsola
                  (adaptadores de salida)

Todas las flechas de dependencia apuntan hacia el núcleo. El núcleo no importa nada de archivos ni de consola.

## 3. Decisiones

### D1. Arquitectura hexagonal
- Problema: la lógica no se puede probar sin disco ni consola.
- Decisión: núcleo con puertos de salida y adaptadores.
- Alternativa descartada: arquitectura en capas con el negocio apoyado en una clase de datos concreta; ata las reglas al almacenamiento.
- Se revisaría si: aparecen varias interfaces de entrada y las capas se quedan cortas, o si el sistema se reduce a un único script de uso puntual.

### D2. Strategy para los descuentos
- Problema: cada tipo de cliente nuevo obligaba a editar la función.
- Decisión: interfaz `Descuento` y un diccionario tipo → estrategia en la raíz de composición.
- Alternativa descartada: mantener el `if/elif`, legítimo con tres tipos fijos; se descarta porque la tienda prevé nuevos tipos y el `if` ya causó ediciones en código que además guarda y muestra.
- Se revisaría si: los tipos se congelan y no hay más de tres; entonces un diccionario de factores bastaría.

### D3. Repository con dos implementaciones
- Problema: el almacenamiento estaba fijo en un archivo dentro de la función.
- Decisión: puerto `RepositorioPedidos`, con adaptadores de memoria (pruebas) y de archivo (producción), que conserva el formato heredado.
- Alternativa descartada: pasar la ruta del archivo como argumento; no permite sustituirlo en pruebas sin tocar el disco.
- Se revisaría si: el volumen de pedidos obliga a una base de datos; bastaría un tercer adaptador.

### D4. Inyección por constructor y raíz de composición
- Problema: dependencias ocultas dentro de la función.
- Decisión: `PedidoServicio` recibe repositorio, notificador y descuentos; solo la raíz de composición crea clases concretas.
- Alternativa descartada: un Singleton para el repositorio; crea estado global y dependencias ocultas.
- Se revisaría si: el constructor supera las cuatro o cinco dependencias; sería señal de que el servicio hace demasiado.

## 4. Patrones descartados

- CQRS: hay una sola operación de escritura y lecturas triviales; no hay dolor que separar.
- Event Sourcing: nadie necesita auditar ni reconstruir el historial de un pedido; sería complejidad sin dolor.
- Microservicios: un único equipo, una carga pequeña y ningún ritmo de cambio distinto; se mantiene un monolito modular.
- Observer para notificar: hay un solo notificador fijo; un puerto basta. Se revisaría si varios interesados distintos necesitan enterarse.

## 5. Verificación

- La prueba de equivalencia compara total y contenido del archivo entre el sistema heredado y el nuevo para tres pedidos y confirma que ambos fallan con tipos desconocidos.
- Núcleo probado con dobles; adaptadores probados con un contrato común.
- Pasos de la migración: fijar con pruebas, extraer estrategias, introducir puertos, escribir adaptadores, montar en la raíz de composición, comparar y, por último, borrar el heredado.
