from descuentos import politicas_por_defecto
from memoria import NotificadorMemoria, RepositorioMemoria
from servicio import ServicioPedidos

def main():
    repositorio = RepositorioMemoria()
    notificador = NotificadorMemoria()
    servicio = ServicioPedidos(politicas_por_defecto(), repositorio, notificador)
    for cliente, importe in [("vip", 200), ("estandar", 50), ("empleado", 100)]:
        print(f"{cliente} {importe} -> {servicio.procesar(cliente, importe):.2f}")
    print(f"Pedidos guardados: {len(repositorio.listar())}")
    print(notificador.mensajes[-1])

if __name__ == "__main__":
    main()
