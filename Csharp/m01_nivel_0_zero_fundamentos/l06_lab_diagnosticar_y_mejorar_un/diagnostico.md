# Diagnóstico de GestorFacturas

Descripción: "calcula el total Y aplica descuentos Y imprime el recibo" -> tiene "y", cohesión baja.

| Principio | ¿Violado? | Prueba | Corrección |
|-----------|-----------|--------|------------|
| S | Sí | Una clase con tres razones de cambio: reglas de descuento, formato del recibo y destino de salida | Separar en Descuento, formato del recibo y Salida |
| O | Sí | La cadena if/elif por tipo de cliente se edita con cada tipo nuevo | Una interfaz Descuento con una clase por tipo |
| L | No aplica | No hay herencia todavía | - |
| I | No aplica | No hay interfaces grandes | Mantener interfaces de un solo método |
| D | Sí | print / Console.WriteLine está dentro de la lógica | Recibir una Salida por el constructor |
