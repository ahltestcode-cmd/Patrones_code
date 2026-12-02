from agenda.dominio import ErrorAgenda
from agenda.repositorio import RepositorioMemoria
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

def main() -> None:
    repositorio = RepositorioMemoria()
    servicio = ServicioAgenda(repositorio)
    presentar(servicio)
    presentar(servicio)

if __name__ == "__main__":
    main()
