# Decisiones de diseño

## 1. Strategy para los descuentos
- Problema: cada cliente nuevo obligaba a editar una cascada de `if` anidados y ya hubo que tocarla tres veces.
- Decisión: una `PoliticaDescuento` por tipo de cliente, elegida por un diccionario.
- Alternativa descartada: dejar los `if` y solo aplanarlos con guardas; sirve con 2 tipos, no con tipos que siguen creciendo.
- Se revisa si: los descuentos pasan a depender de varias condiciones a la vez (entonces, un motor de reglas).

## 2. Servicio con repositorio y notificador inyectados
- Problema: el singleton `Registro` ocultaba la dependencia y obligaba a reiniciar estado global en cada prueba.
- Decisión: interfaces `RepositorioPedidos` y `Notificador`, implementaciones en memoria y montaje en la raíz de composición.
- Alternativa descartada: pasar el `Registro` como parámetro global; mantenía a una clase con dos responsabilidades.
- Se revisa si: hay que guardar en archivo o base de datos (se añade otra implementación, sin tocar el servicio).

## 3. No aplicado: fábrica de políticas y CQRS
- Problema: ninguno hoy; hay tres políticas estables y un solo flujo de escritura.
- Decisión: no añadir una `Factory` de políticas ni separar comandos y consultas.
- Alternativa descartada: ambos patrones; costarían clases e indirección sin resolver ningún dolor medible.
- Se revisa si: las políticas necesitan datos externos para construirse o aparecen consultas de lectura complejas.
