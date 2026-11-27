from gestor.dominio import TareaBuilder
from gestor.repos import RepositorioMemoria
from gestor.servicio import ServicioTareas
from gestor.soporte import Publicador, PorTitulo

def mostrar(tareas):
    for t in tareas:
        print(f"  {t.id} {t.titulo} [{t.estado.nombre}] p{t.prioridad}")

def main():
    bus = Publicador()
    bus.suscribir(lambda mensaje: print("  [aviso]", mensaje))
    servicio = ServicioTareas(RepositorioMemoria(), bus)

    informe = servicio.crear(
        TareaBuilder().titulo("Escribir informe").prioridad(2).etiqueta("trabajo").construir())
    factura = servicio.crear(TareaBuilder().titulo("Pagar factura").prioridad(1).construir())
    servicio.iniciar(informe)
    servicio.completar(informe)
    servicio.deshacer()
    servicio.duplicar(factura)

    print("Por prioridad:")
    mostrar(servicio.listar())
    print("Por título:")
    mostrar(servicio.listar(PorTitulo()))

    grupo = servicio.agrupar("Hoy", [informe, factura])
    print("Pendientes del grupo:", grupo.pendientes())
    print("Recorrido:", ", ".join(t.titulo for t in grupo.recorrer()))

if __name__ == "__main__":
    main()
