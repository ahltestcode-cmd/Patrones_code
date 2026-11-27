class AdaptadorConsola:
    def __init__(self, caso_de_uso):
        self._caso_de_uso = caso_de_uso  # puerto de entrada

    def procesar(self, linea):
        email, nombre = linea.split(",")
        try:
            self._caso_de_uso.ejecutar(email.strip(), nombre.strip())
            print("OK")
        except ValueError as error:
            print(f"Error: {error}")

if __name__ == "__main__":
    repositorio = RepositorioMemoria()
    servicio = ServicioRegistro(repositorio, NotificadorConsola())
    consola = AdaptadorConsola(servicio)
    consola.procesar("ana@correo.com, Ana")
    consola.procesar("ana@correo.com, Ana")
    # Salida:
    # [aviso] Bienvenido, Ana
    # OK
    # Error: El email ya está registrado
