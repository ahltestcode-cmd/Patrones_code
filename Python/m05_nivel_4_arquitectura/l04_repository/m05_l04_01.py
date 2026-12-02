class ServicioTareas:
    def __init__(self):
        self._datos = {}  # detalle de almacenamiento dentro del negocio

    def crear(self, id, titulo):
        if not titulo:
            raise ValueError("El título es obligatorio")
        self._datos[id] = {"id": id, "titulo": titulo, "hecha": False}

    def completar(self, id):
        self._datos[id]["hecha"] = True

servicio = ServicioTareas()
servicio.crear(1, "Estudiar Repository")
servicio.completar(1)
print(servicio._datos[1])  # {'id': 1, 'titulo': 'Estudiar Repository', 'hecha': True}
