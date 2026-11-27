class RepositorioMemoria:
    def __init__(self):
        self.guardados = []

    def guardar(self, titulo):
        self.guardados.append(titulo)

    def listar(self):
        return list(self.guardados)

class ServicioTareas:
    def __init__(self, repositorio):
        self._repositorio = repositorio

    def añadir(self, titulo):
        limpio = titulo.strip()
        if not limpio:
            raise ValueError("El título no puede estar vacío")
        self._repositorio.guardar(limpio)

falso = RepositorioMemoria()
servicio = ServicioTareas(falso)

servicio.añadir("  Pagar  ")
assert falso.guardados == ["Pagar"]  # se limpia antes de guardar

try:
    servicio.añadir("  ")
    assert False, "debió fallar"
except ValueError:
    pass
assert falso.guardados == ["Pagar"]  # lo inválido no se guardó
print("Pruebas OK")  # Pruebas OK
