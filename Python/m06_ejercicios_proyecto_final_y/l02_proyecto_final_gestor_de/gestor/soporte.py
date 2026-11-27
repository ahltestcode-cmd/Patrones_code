class Publicador:
    def __init__(self):
        self._suscriptores = []

    def suscribir(self, funcion):
        self._suscriptores.append(funcion)

    def publicar(self, mensaje):
        for funcion in self._suscriptores:
            funcion(mensaje)

class PorPrioridad:
    def ordenar(self, tareas):
        return sorted(tareas, key=lambda t: (t.prioridad, t.id))

class PorTitulo:
    def ordenar(self, tareas):
        return sorted(tareas, key=lambda t: t.titulo.lower())
