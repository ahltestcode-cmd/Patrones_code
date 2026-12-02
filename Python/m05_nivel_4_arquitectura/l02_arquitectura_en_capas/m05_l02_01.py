lista_tareas = []  # "base de datos" en memoria

def añadir_tarea_en_consola(titulo):
    # Regla de negocio mezclada
    if not titulo.strip():
        print("Error: el título no puede estar vacío")
        return
    # Acceso a datos mezclado
    lista_tareas.append(titulo.strip())
    # Presentación mezclada
    print(f"Tarea añadida: {titulo.strip()}")

añadir_tarea_en_consola("  Estudiar capas ")  # Tarea añadida: Estudiar capas
añadir_tarea_en_consola("   ")                # Error: el título no puede estar vacío
