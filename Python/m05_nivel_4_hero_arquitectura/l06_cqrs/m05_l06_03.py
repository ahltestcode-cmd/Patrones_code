@dataclass(frozen=True)
class ResumenProducto:
    nombre: str
    precio_texto: str

@dataclass(frozen=True)
class ListarProductos:
    precio_maximo: float = float("inf")

@dataclass(frozen=True)
class BuscarProducto:
    id: int

class ManejadorConsultas:
    def __init__(self, repositorio):
        self._repo = repositorio

    def listar(self, consulta):
        productos = [p for p in self._repo.listar() if p.precio <= consulta.precio_maximo]
        return [ResumenProducto(p.nombre, f"{p.precio:.2f} EUR") for p in sorted(productos, key=lambda p: p.nombre)]

    def buscar(self, consulta):
        p = self._repo.obtener(consulta.id)
        return None if p is None else ResumenProducto(p.nombre, f"{p.precio:.2f} EUR")

consultas = ManejadorConsultas(repo)
manejador.crear(CrearProducto(2, "cuaderno", 3.0))
print(consultas.listar(ListarProductos()))
# [ResumenProducto(nombre='cuaderno', precio_texto='3.00 EUR'), ResumenProducto(nombre='lapiz', precio_texto='2.00 EUR')]
print(consultas.buscar(BuscarProducto(1)))  # ResumenProducto(nombre='lapiz', precio_texto='2.00 EUR')
