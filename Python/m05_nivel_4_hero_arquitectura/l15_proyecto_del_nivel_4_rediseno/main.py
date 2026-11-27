import os
from pedidos.adaptadores import NotificadorConsola, RepositorioArchivo
from pedidos.nucleo import DescuentoPorcentual, Linea, PedidoServicio, SinDescuento

def construir_servicio(ruta):
    descuentos = {
        "normal": SinDescuento(),
        "vip": DescuentoPorcentual(0.90),
        "empleado": DescuentoPorcentual(0.80),
    }
    return PedidoServicio(RepositorioArchivo(ruta), NotificadorConsola(), descuentos)

if __name__ == "__main__":
    ruta = "pedidos.txt"
    if os.path.exists(ruta):
        os.remove(ruta)
    servicio = construir_servicio(ruta)
    servicio.crear("Ana", "vip", [Linea("lapiz", 2.5, 4)])
    servicio.crear("Luis", "empleado", [Linea("cuaderno", 3.2, 3), Linea("goma", 0.5, 2)])
    servicio.crear("Eva", "normal", [Linea("regla", 1.99, 3)])
    print(f"Total de pedidos: {len(servicio.listar())}")
