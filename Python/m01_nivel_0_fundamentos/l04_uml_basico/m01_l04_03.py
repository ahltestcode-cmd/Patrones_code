class Alumno:
    def __init__(self, nombre):
        self.nombre = nombre

class Profesor:
    def __init__(self):
        self.alumnos = []  # asociación: referencias a objetos externos

    def matricular(self, alumno):
        self.alumnos.append(alumno)

ana = Alumno("Ana")      # existe por sí misma
prof = Profesor()
prof.matricular(ana)
print(len(prof.alumnos))  # 1
print(ana.nombre)         # Ana (sigue viva sin el profesor)
