import sys
from agenda.dominio import ErrorAgenda
from agenda.repositorio import RepositorioArchivo, RepositorioContactos, RepositorioMemoria
from agenda.servicio import ServicioAgenda

def presentar(servicio: ServicioAgenda, leer=input, escribir=print) -> None:
    nombre = leer("Nombre: ")
    correo = leer("Correo: ")
    try:
        servicio.agregar(nombre, correo)
    except ErrorAgenda as error:
        escribir(f"Error: {error}")
    for c in servicio.listar():
        escribir(f"{c.nombre} <{c.correo}>")

def crear_repositorio(argumentos: list[str]) -> RepositorioContactos:
    if len(argumentos) >= 2 and argumentos[0] == "--archivo":
        return RepositorioArchivo(argumentos[1])
    return RepositorioMemoria()

def main() -> None:
    repositorio = crear_repositorio(sys.argv[1:])
    servicio = ServicioAgenda(repositorio)
    presentar(servicio)

if __name__ == "__main__":
    main()
