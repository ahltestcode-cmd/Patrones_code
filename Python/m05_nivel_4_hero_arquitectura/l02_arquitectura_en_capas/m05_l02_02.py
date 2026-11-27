class RepositorioTareas:  # Capa de datos
    def __init__(self):
        self._tareas = []

    def guardar(self, titulo):
        self._tareas.append(titulo)

    def listar(self):
        return list(self._tareas)

class ServicioTareas:  # Capa de negocio
    def __init__(self, repositorio):
        self._repositorio = repositorio

    def añadir(self, titulo):
        limpio = titulo.strip()
        if not limpio:
            raise ValueError("El título no puede estar vacío")
        self._repositorio.guardar(limpio)
        return limpio

    def todas(self):
        return self._repositorio.listar()

class ConsolaTareas:  # Capa de presentación
    def __init__(self, servicio):
        self._servicio = servicio

    def añadir(self, texto):
        try:
            titulo = self._servicio.añadir(texto)
            print(f"Tarea añadida: {titulo}")
        except ValueError as error:
            print(f"Error: {error}")

    def mostrar(self):
        for numero, titulo in enumerate(self._servicio.todas(), start=1):
            print(f"{numero}. {titulo}")

# Composición: se monta de abajo hacia arriba
consola = ConsolaTareas(ServicioTareas(RepositorioTareas()))
consola.añadir("  Estudiar capas ")  # Tarea añadida: Estudiar capas
consola.añadir("   ")                # Error: El título no puede estar vacío
consola.mostrar()                    # 1. Estudiar capas
