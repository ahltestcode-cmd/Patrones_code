import os
import tempfile

def probar_archivo():
    carpeta = tempfile.mkdtemp()
    ruta = os.path.join(carpeta, "t.json")

    ServicioTareas(RepositorioArchivo(ruta)).crear("Persistir")

    # Un repositorio nuevo sobre el mismo archivo ve los datos
    otro = ServicioTareas(RepositorioArchivo(ruta))
    pendientes = otro.pendientes()
    assert [t.titulo for t in pendientes] == ["Persistir"]
    print("Archivo OK")

probar_archivo()  # Archivo OK
