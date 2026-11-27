class Configuracion:
    _instancia = None  # atributo de clase: guarda la única instancia

    def __new__(cls):
        if cls._instancia is None:
            cls._instancia = super().__new__(cls)
            cls._instancia.idioma = "es"  # se inicializa una sola vez
        return cls._instancia

a = Configuracion()
b = Configuracion()
a.idioma = "en"
print(b.idioma)   # en  -> es el mismo objeto
print(a is b)     # True
