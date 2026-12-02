# Código de «Patrones de diseño de software»

Aquí están los ejemplos y las soluciones de los Labs del manual, en **Python** y **C#**.

## Cómo encontrar un ejemplo

En el libro, encima de cada bloque de código de las lecciones hay un nombre como `m02_l01_01.py`:

- `m02`: el módulo. `l01`: la lección. `01`: el ejemplo dentro de la lección.
- Las versiones en Python y C# de un ejemplo tienen el mismo número: `.py` está en `Python/` y `.cs` en `Csharp/`.
- Por ejemplo, `m02_l01_01.py` está en `Python/m02_…/l01_…/`.

Los Labs conservan los nombres de archivo que usa el libro. Cuando el libro dice `cd python` o `cd csharp`, aquí es la carpeta del Lab dentro de `Python/` o de `Csharp/`.

Cada Lab tiene su solución completa. Los documentos que forman parte de ella y no son de un lenguaje (diagnósticos, decisiones, diagramas) están en las dos carpetas.

## Cómo ejecutarlo

**Python.** Un ejemplo: `python m02_l01_01.py`. Los tests de un Lab: instala `pytest` (`python -m pip install pytest`) y ejecuta `python -m pytest -q` en su carpeta.

**C#.** Los Labs traen su proyecto (`.csproj`, .NET 10): usa `dotnet run` y `dotnet test` como indica cada Lab. Los ejemplos de las lecciones son archivos sueltos: con el SDK de .NET 10 o posterior se ejecutan con `dotnet run m02_l01_01.cs`.

## Órdenes y pasos de las prácticas

Los archivos `.ps1`, `.sh` y `.bat` son las órdenes que el libro manda escribir en la terminal. Ábrelos y cópialas según indique el libro: no están pensados para ejecutarlos enteros.

Las carpetas que acaban en `_pasos` tienen lo que una práctica usa por el camino: órdenes, código de partida y versiones intermedias de sus pasos. La solución completa está en la carpeta de la práctica, sin ese final.

## Contenido


### Introducción y cómo usar este manual

| N.º | Lección | Python | C# |
|---|---|---|---|
| l01 | Qué es un patrón y para quién es | [3 archivos](Python/m00_introduccion_y_como_usar_este/l01_que_es_un_patron_y_para_quien) | [3 archivos](Csharp/m00_introduccion_y_como_usar_este/l01_que_es_un_patron_y_para_quien) |
| l02 | Mapa de niveles | [1 archivo](Python/m00_introduccion_y_como_usar_este/l02_mapa_de_niveles) | [1 archivo](Csharp/m00_introduccion_y_como_usar_este/l02_mapa_de_niveles) |
| l03 | Cómo estudiar cada patrón | [2 archivos](Python/m00_introduccion_y_como_usar_este/l03_como_estudiar_cada_patron) | [2 archivos](Csharp/m00_introduccion_y_como_usar_este/l03_como_estudiar_cada_patron) |

### Nivel 0 · Fundamentos

| N.º | Lección | Python | C# |
|---|---|---|---|
| l01 | Programación orientada a objetos (POO) | [6 archivos](Python/m01_nivel_0_fundamentos/l01_programacion_orientada_a) | [6 archivos](Csharp/m01_nivel_0_fundamentos/l01_programacion_orientada_a) |
| l02 | Principios SOLID | [12 archivos](Python/m01_nivel_0_fundamentos/l02_principios_solid) | [11 archivos](Csharp/m01_nivel_0_fundamentos/l02_principios_solid) |
| l03 | Acoplamiento y cohesión | [6 archivos](Python/m01_nivel_0_fundamentos/l03_acoplamiento_y_cohesion) | [5 archivos](Csharp/m01_nivel_0_fundamentos/l03_acoplamiento_y_cohesion) |
| l04 | UML básico | [6 archivos](Python/m01_nivel_0_fundamentos/l04_uml_basico) | [6 archivos](Csharp/m01_nivel_0_fundamentos/l04_uml_basico) |
| l05 | Anatomía de un patrón | [2 archivos](Python/m01_nivel_0_fundamentos/l05_anatomia_de_un_patron) | [2 archivos](Csharp/m01_nivel_0_fundamentos/l05_anatomia_de_un_patron) |
| l06 | Lab: diagnosticar y mejorar un diseño con SOLID | [4 archivos](Python/m01_nivel_0_fundamentos/l06_lab_diagnosticar_y_mejorar_un) | [6 archivos](Csharp/m01_nivel_0_fundamentos/l06_lab_diagnosticar_y_mejorar_un) |
| l07 | Proyecto del Nivel 0: rediseño de un sistema de pedidos | [5 archivos](Python/m01_nivel_0_fundamentos/l07_proyecto_del_nivel_0_rediseno) | [7 archivos](Csharp/m01_nivel_0_fundamentos/l07_proyecto_del_nivel_0_rediseno) |

### Nivel 1 · Básico: los seis imprescindibles

| N.º | Lección | Python | C# |
|---|---|---|---|
| l01 | Singleton | [3 archivos](Python/m02_nivel_1_basico_los_seis/l01_singleton) | [3 archivos](Csharp/m02_nivel_1_basico_los_seis/l01_singleton) |
| l02 | Factory Method | [3 archivos](Python/m02_nivel_1_basico_los_seis/l02_factory_method) | [3 archivos](Csharp/m02_nivel_1_basico_los_seis/l02_factory_method) |
| l03 | Builder | [4 archivos](Python/m02_nivel_1_basico_los_seis/l03_builder) | [4 archivos](Csharp/m02_nivel_1_basico_los_seis/l03_builder) |
| l04 | Adapter | [3 archivos](Python/m02_nivel_1_basico_los_seis/l04_adapter) | [3 archivos](Csharp/m02_nivel_1_basico_los_seis/l04_adapter) |
| l05 | Observer | [3 archivos](Python/m02_nivel_1_basico_los_seis/l05_observer) | [3 archivos](Csharp/m02_nivel_1_basico_los_seis/l05_observer) |
| l06 | Strategy | [4 archivos](Python/m02_nivel_1_basico_los_seis/l06_strategy) | [4 archivos](Csharp/m02_nivel_1_basico_los_seis/l06_strategy) |
| l07 | Lab: elegir y aplicar un patrón básico | [10 archivos](Python/m02_nivel_1_basico_los_seis/l07_lab_elegir_y_aplicar_un_patron) | [12 archivos](Csharp/m02_nivel_1_basico_los_seis/l07_lab_elegir_y_aplicar_un_patron) |
| l08 | Proyecto del Nivel 1: sistema de notificaciones configurable | [13 archivos](Python/m02_nivel_1_basico_los_seis/l08_proyecto_del_nivel_1_sistema) | [15 archivos](Csharp/m02_nivel_1_basico_los_seis/l08_proyecto_del_nivel_1_sistema) |

### Nivel 2 · Intermedio: estructurar y extender

| N.º | Lección | Python | C# |
|---|---|---|---|
| l01 | Decorator | [4 archivos](Python/m03_nivel_2_intermedio_estructurar/l01_decorator) | [4 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l01_decorator) |
| l02 | Facade | [3 archivos](Python/m03_nivel_2_intermedio_estructurar/l02_facade) | [3 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l02_facade) |
| l03 | Proxy | [4 archivos](Python/m03_nivel_2_intermedio_estructurar/l03_proxy) | [4 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l03_proxy) |
| l04 | Command | [5 archivos](Python/m03_nivel_2_intermedio_estructurar/l04_command) | [5 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l04_command) |
| l05 | State | [3 archivos](Python/m03_nivel_2_intermedio_estructurar/l05_state) | [3 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l05_state) |
| l06 | Template Method | [4 archivos](Python/m03_nivel_2_intermedio_estructurar/l06_template_method) | [4 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l06_template_method) |
| l07 | Abstract Factory | [4 archivos](Python/m03_nivel_2_intermedio_estructurar/l07_abstract_factory) | [4 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l07_abstract_factory) |
| l08 | Composite | [3 archivos](Python/m03_nivel_2_intermedio_estructurar/l08_composite) | [3 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l08_composite) |
| l09 | Comparativa: patrones que se parecen | [3 archivos](Python/m03_nivel_2_intermedio_estructurar/l09_comparativa_patrones_que_se) | [3 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l09_comparativa_patrones_que_se) |
| l10 | Lab: refactorizar con patrones estructurales y de comportamiento | [2 archivos](Python/m03_nivel_2_intermedio_estructurar/l10_lab_refactorizar_con_patrones) | [3 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l10_lab_refactorizar_con_patrones) |
| l11 | Proyecto del Nivel 2: editor de documentos extensible | [7 archivos](Python/m03_nivel_2_intermedio_estructurar/l11_proyecto_del_nivel_2_editor_de) | [10 archivos](Csharp/m03_nivel_2_intermedio_estructurar/l11_proyecto_del_nivel_2_editor_de) |

### Nivel 3 · Avanzado: casos especiales y combinaciones

| N.º | Lección | Python | C# |
|---|---|---|---|
| l01 | Chain of Responsibility | [4 archivos](Python/m04_nivel_3_avanzado_casos/l01_chain_of_responsibility) | [4 archivos](Csharp/m04_nivel_3_avanzado_casos/l01_chain_of_responsibility) |
| l02 | Mediator | [3 archivos](Python/m04_nivel_3_avanzado_casos/l02_mediator) | [3 archivos](Csharp/m04_nivel_3_avanzado_casos/l02_mediator) |
| l03 | Visitor | [4 archivos](Python/m04_nivel_3_avanzado_casos/l03_visitor) | [4 archivos](Csharp/m04_nivel_3_avanzado_casos/l03_visitor) |
| l04 | Memento | [4 archivos](Python/m04_nivel_3_avanzado_casos/l04_memento) | [4 archivos](Csharp/m04_nivel_3_avanzado_casos/l04_memento) |
| l05 | Bridge | [3 archivos](Python/m04_nivel_3_avanzado_casos/l05_bridge) | [3 archivos](Csharp/m04_nivel_3_avanzado_casos/l05_bridge) |
| l06 | Flyweight | [4 archivos](Python/m04_nivel_3_avanzado_casos/l06_flyweight) | [4 archivos](Csharp/m04_nivel_3_avanzado_casos/l06_flyweight) |
| l07 | Iterator | [5 archivos](Python/m04_nivel_3_avanzado_casos/l07_iterator) | [5 archivos](Csharp/m04_nivel_3_avanzado_casos/l07_iterator) |
| l08 | Prototype | [5 archivos](Python/m04_nivel_3_avanzado_casos/l08_prototype) | [5 archivos](Csharp/m04_nivel_3_avanzado_casos/l08_prototype) |
| l09 | Combinar patrones | [3 archivos](Python/m04_nivel_3_avanzado_casos/l09_combinar_patrones) | [3 archivos](Csharp/m04_nivel_3_avanzado_casos/l09_combinar_patrones) |
| l10 | Lab: resolver casos con patrones avanzados | [5 archivos](Python/m04_nivel_3_avanzado_casos/l10_lab_resolver_casos_con) | [8 archivos](Csharp/m04_nivel_3_avanzado_casos/l10_lab_resolver_casos_con) |
| l11 | Proyecto del Nivel 3: motor de reglas y flujos de trabajo | [10 archivos](Python/m04_nivel_3_avanzado_casos/l11_proyecto_del_nivel_3_motor_de) | [12 archivos](Csharp/m04_nivel_3_avanzado_casos/l11_proyecto_del_nivel_3_motor_de) |

### Nivel 4 · Arquitectura, antipatrones y criterio

| N.º | Lección | Python | C# |
|---|---|---|---|
| l01 | MVC y MVVM | [4 archivos](Python/m05_nivel_4_arquitectura/l01_mvc_y_mvvm) | [4 archivos](Csharp/m05_nivel_4_arquitectura/l01_mvc_y_mvvm) |
| l02 | Arquitectura en capas | [4 archivos](Python/m05_nivel_4_arquitectura/l02_arquitectura_en_capas) | [4 archivos](Csharp/m05_nivel_4_arquitectura/l02_arquitectura_en_capas) |
| l03 | Arquitectura hexagonal | [4 archivos](Python/m05_nivel_4_arquitectura/l03_arquitectura_hexagonal) | [4 archivos](Csharp/m05_nivel_4_arquitectura/l03_arquitectura_hexagonal) |
| l04 | Repository | [4 archivos](Python/m05_nivel_4_arquitectura/l04_repository) | [4 archivos](Csharp/m05_nivel_4_arquitectura/l04_repository) |
| l05 | Inyección de dependencias | [5 archivos](Python/m05_nivel_4_arquitectura/l05_inyeccion_de_dependencias) | [4 archivos](Csharp/m05_nivel_4_arquitectura/l05_inyeccion_de_dependencias) |
| l06 | CQRS | [4 archivos](Python/m05_nivel_4_arquitectura/l06_cqrs) | [4 archivos](Csharp/m05_nivel_4_arquitectura/l06_cqrs) |
| l07 | Event Sourcing | [5 archivos](Python/m05_nivel_4_arquitectura/l07_event_sourcing) | [5 archivos](Csharp/m05_nivel_4_arquitectura/l07_event_sourcing) |
| l08 | Microservicios | [3 archivos](Python/m05_nivel_4_arquitectura/l08_microservicios) | [3 archivos](Csharp/m05_nivel_4_arquitectura/l08_microservicios) |
| l09 | Lab: de una capa única a una arquitectura desacoplada | [5 archivos](Python/m05_nivel_4_arquitectura/l09_lab_de_una_capa_unica_a_una) | [8 archivos](Csharp/m05_nivel_4_arquitectura/l09_lab_de_una_capa_unica_a_una) |
| l10 | Ejemplo: Repository + inyección de dependencias | [7 archivos](Python/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion) | [7 archivos](Csharp/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion) |
| l11 | Antipatrones | [7 archivos](Python/m05_nivel_4_arquitectura/l11_antipatrones) | [7 archivos](Csharp/m05_nivel_4_arquitectura/l11_antipatrones) |
| l12 | Refactorizar hacia patrones | [5 archivos](Python/m05_nivel_4_arquitectura/l12_refactorizar_hacia_patrones) | [4 archivos](Csharp/m05_nivel_4_arquitectura/l12_refactorizar_hacia_patrones) |
| l13 | Cómo elegir con criterio | [2 archivos](Python/m05_nivel_4_arquitectura/l13_como_elegir_con_criterio) | [2 archivos](Csharp/m05_nivel_4_arquitectura/l13_como_elegir_con_criterio) |
| l14 | Lab: auditar y refactorizar un proyecto con antipatrones | [7 archivos](Python/m05_nivel_4_arquitectura/l14_lab_auditar_y_refactorizar_un) | [8 archivos](Csharp/m05_nivel_4_arquitectura/l14_lab_auditar_y_refactorizar_un) |
| l15 | Proyecto del Nivel 4: rediseño arquitectónico de un sistema heredado | [10 archivos](Python/m05_nivel_4_arquitectura/l15_proyecto_del_nivel_4_rediseno) | [12 archivos](Csharp/m05_nivel_4_arquitectura/l15_proyecto_del_nivel_4_rediseno) |

### Ejercicios, proyecto final y recursos

| N.º | Lección | Python | C# |
|---|---|---|---|
| l01 | Ejercicios por nivel | [8 archivos](Python/m06_ejercicios_proyecto_final_y/l01_ejercicios_por_nivel) | [10 archivos](Csharp/m06_ejercicios_proyecto_final_y/l01_ejercicios_por_nivel) |
| l02 | Proyecto final: gestor de tareas | [9 archivos](Python/m06_ejercicios_proyecto_final_y/l02_proyecto_final_gestor_de) | [10 archivos](Csharp/m06_ejercicios_proyecto_final_y/l02_proyecto_final_gestor_de) |
| l03 | Checklist de dominio | [1 archivo](Python/m06_ejercicios_proyecto_final_y/l03_checklist_de_dominio) | [1 archivo](Csharp/m06_ejercicios_proyecto_final_y/l03_checklist_de_dominio) |
| l04 | Recursos recomendados | [1 archivo](Python/m06_ejercicios_proyecto_final_y/l04_recursos_recomendados) | [1 archivo](Csharp/m06_ejercicios_proyecto_final_y/l04_recursos_recomendados) |

## Ejemplos de Python que no se ejecutan solos

Son fragmentos: usan algo que se define en otra parte de la lección, o no son un programa completo.

- [`m01_l03_06.py`](Python/m01_nivel_0_fundamentos/l03_acoplamiento_y_cohesion/m01_l03_06.py)
- [`m02_l01_03.py`](Python/m02_nivel_1_basico_los_seis/l01_singleton/m02_l01_03.py)
- [`m02_l02_03.py`](Python/m02_nivel_1_basico_los_seis/l02_factory_method/m02_l02_03.py)
- [`m02_l05_03.py`](Python/m02_nivel_1_basico_los_seis/l05_observer/m02_l05_03.py)
- [`m03_l01_04.py`](Python/m03_nivel_2_intermedio_estructurar/l01_decorator/m03_l01_04.py)
- [`m03_l03_04.py`](Python/m03_nivel_2_intermedio_estructurar/l03_proxy/m03_l03_04.py)
- [`m03_l04_05.py`](Python/m03_nivel_2_intermedio_estructurar/l04_command/m03_l04_05.py)
- [`m03_l05_03.py`](Python/m03_nivel_2_intermedio_estructurar/l05_state/m03_l05_03.py)
- [`m03_l07_03.py`](Python/m03_nivel_2_intermedio_estructurar/l07_abstract_factory/m03_l07_03.py)
- [`m03_l07_04.py`](Python/m03_nivel_2_intermedio_estructurar/l07_abstract_factory/m03_l07_04.py)
- [`m03_l08_03.py`](Python/m03_nivel_2_intermedio_estructurar/l08_composite/m03_l08_03.py)
- [`m04_l01_04.py`](Python/m04_nivel_3_avanzado_casos/l01_chain_of_responsibility/m04_l01_04.py)
- [`m04_l02_03.py`](Python/m04_nivel_3_avanzado_casos/l02_mediator/m04_l02_03.py)
- [`m04_l03_03.py`](Python/m04_nivel_3_avanzado_casos/l03_visitor/m04_l03_03.py)
- [`m04_l03_04.py`](Python/m04_nivel_3_avanzado_casos/l03_visitor/m04_l03_04.py)
- [`m04_l04_03.py`](Python/m04_nivel_3_avanzado_casos/l04_memento/m04_l04_03.py)
- [`m04_l04_04.py`](Python/m04_nivel_3_avanzado_casos/l04_memento/m04_l04_04.py)
- [`m04_l09_02.py`](Python/m04_nivel_3_avanzado_casos/l09_combinar_patrones/m04_l09_02.py)
- [`m04_l09_03.py`](Python/m04_nivel_3_avanzado_casos/l09_combinar_patrones/m04_l09_03.py)
- [`m05_l01_03.py`](Python/m05_nivel_4_arquitectura/l01_mvc_y_mvvm/m05_l01_03.py)
- [`m05_l03_02.py`](Python/m05_nivel_4_arquitectura/l03_arquitectura_hexagonal/m05_l03_02.py)
- [`m05_l03_03.py`](Python/m05_nivel_4_arquitectura/l03_arquitectura_hexagonal/m05_l03_03.py)
- [`m05_l03_04.py`](Python/m05_nivel_4_arquitectura/l03_arquitectura_hexagonal/m05_l03_04.py)
- [`m05_l04_03.py`](Python/m05_nivel_4_arquitectura/l04_repository/m05_l04_03.py)
- [`m05_l04_04.py`](Python/m05_nivel_4_arquitectura/l04_repository/m05_l04_04.py)
- [`m05_l05_03.py`](Python/m05_nivel_4_arquitectura/l05_inyeccion_de_dependencias/m05_l05_03.py)
- [`m05_l05_04.py`](Python/m05_nivel_4_arquitectura/l05_inyeccion_de_dependencias/m05_l05_04.py)
- [`m05_l06_03.py`](Python/m05_nivel_4_arquitectura/l06_cqrs/m05_l06_03.py)
- [`m05_l06_04.py`](Python/m05_nivel_4_arquitectura/l06_cqrs/m05_l06_04.py)
- [`m05_l10_02.py`](Python/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion/m05_l10_02.py)
- [`m05_l10_03.py`](Python/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion/m05_l10_03.py)
- [`m05_l10_04.py`](Python/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion/m05_l10_04.py)
- [`m05_l10_05.py`](Python/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion/m05_l10_05.py)
- [`m05_l10_06.py`](Python/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion/m05_l10_06.py)
- [`m05_l10_07.py`](Python/m05_nivel_4_arquitectura/l10_ejemplo_repository_inyeccion/m05_l10_07.py)
- [`m05_l11_07.py`](Python/m05_nivel_4_arquitectura/l11_antipatrones/m05_l11_07.py)
- [`m05_l12_02.py`](Python/m05_nivel_4_arquitectura/l12_refactorizar_hacia_patrones/m05_l12_02.py)
- [`m05_l12_04.py`](Python/m05_nivel_4_arquitectura/l12_refactorizar_hacia_patrones/m05_l12_04.py)
- [`m05_l12_05.py`](Python/m05_nivel_4_arquitectura/l12_refactorizar_hacia_patrones/m05_l12_05.py)
