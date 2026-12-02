from dataclasses import dataclass

@dataclass
class Producto:
    id: int
    nombre: str
    precio: float

class RepositorioProductos:
    def agregar(self, producto): ...
    def obtener(self, id): ...
    def listar(self): ...

class RepositorioMemoria(RepositorioProductos):
    def __init__(self):
        self._datos = {}

    def agregar(self, producto):
        self._datos[producto.id] = producto

    def obtener(self, id):
        return self._datos.get(id)

    def listar(self):
        return list(self._datos.values())

@dataclass(frozen=True)
class CrearProducto:
    id: int
    nombre: str
    precio: float

@dataclass(frozen=True)
class CambiarPrecio:
    id: int
    nuevo_precio: float

class ManejadorComandos:
    def __init__(self, repositorio):
        self._repo = repositorio

    def crear(self, cmd):
        if cmd.precio <= 0:
            raise ValueError("El precio debe ser positivo")
        if self._repo.obtener(cmd.id) is not None:
            raise ValueError("El producto ya existe")
        self._repo.agregar(Producto(cmd.id, cmd.nombre, cmd.precio))

    def cambiar_precio(self, cmd):
        if cmd.nuevo_precio <= 0:
            raise ValueError("El precio debe ser positivo")
        producto = self._repo.obtener(cmd.id)
        if producto is None:
            raise ValueError("Producto inexistente")
        producto.precio = cmd.nuevo_precio
        self._repo.agregar(producto)

repo = RepositorioMemoria()
manejador = ManejadorComandos(repo)
manejador.crear(CrearProducto(1, "lapiz", 1.5))
manejador.cambiar_precio(CambiarPrecio(1, 2.0))
print(repo.obtener(1))  # Producto(id=1, nombre='lapiz', precio=2.0)
