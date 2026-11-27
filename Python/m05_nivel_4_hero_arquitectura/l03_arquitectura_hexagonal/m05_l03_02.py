class RepositorioMemoria(RepositorioUsuarios):
    def __init__(self):
        self._datos = {}

    def existe(self, email):
        return email in self._datos

    def guardar(self, usuario):
        self._datos[usuario.email] = usuario

class NotificadorConsola(Notificador):
    def avisar(self, mensaje):
        print(f"[aviso] {mensaje}")
