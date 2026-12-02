class Sistema:
    _instancia = None

    def __new__(cls):
        if cls._instancia is None:
            cls._instancia = super().__new__(cls)
            cls._instancia.usuarios = []
        return cls._instancia

    def registrar(self, nombre):
        self.usuarios.append(nombre)

    def informe(self):
        return \", \".join(self.usuarios)

    def enviar_bienvenida(self, nombre):
        print(f\"Hola {nombre}\")
