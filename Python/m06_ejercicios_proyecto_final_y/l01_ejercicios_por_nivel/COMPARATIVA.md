# Comparativa Python y C#

| Nivel | Ejercicio | Python | C# |
|---|---|---|---|
| 0 | Formas | Interfaz con `ABC` y `@abstractmethod`; privacidad por convención `_` | `interface` y `private readonly`; privacidad real |
| 1 | Strategy | Clases con `coste()`; el tipo no se comprueba hasta ejecutar | `IEstrategiaEnvio` obliga a cumplir el contrato al compilar |
| 2 | Decorator | Clase base `DecoradorTexto` con `_interno` | Clase abstracta con campo `protected readonly` y `override` |
| 3 | Chain of Responsibility | `str \| None` y comparación con `is None` | `string?` y operador `?.` para delegar en el siguiente |
| 4 | Repository + DI | `@dataclass(frozen=True)` y `replace` | `record` y expresión `with` |

## Conclusiones

1. El diseño es el mismo: las piezas de cada patrón y sus responsabilidades no cambian de lenguaje.
2. La mayor diferencia es el control de tipos: C# detecta al compilar lo que Python solo descubre al ejecutar o probar.
3. C# me ha dado más ayuda del compilador; Python me ha pedido menos código y más disciplina con las pruebas.
