import sys

def main():
    modo = sys.argv[1] if len(sys.argv) > 1 else "memoria"
    if modo == "archivo":
        repo = RepositorioArchivo("tareas.json")
    else:
        repo = RepositorioMemoria()
    servicio = ServicioTareas(repo)

    t = servicio.crear("Estudiar Repository")
    servicio.crear("Probar la inyección")
    servicio.completar(t.id)
    for p in servicio.pendientes():
        print(p.id, p.titulo)
    # Salida con modo memoria: 2 Probar la inyección

if __name__ == "__main__":
    main()
