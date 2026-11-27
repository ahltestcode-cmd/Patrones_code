using Gestor;

void Mostrar(IEnumerable<Tarea> tareas)
{
    foreach (var t in tareas)
        Console.WriteLine($"  {t.Id} {t.Titulo} [{t.EstadoActual.Nombre}] p{t.Prioridad}");
}

var bus = new Publicador();
bus.Suscribir(mensaje => Console.WriteLine("  [aviso] " + mensaje));
var servicio = new ServicioTareas(new RepositorioMemoria(), bus);

var informe = servicio.Crear(
    new TareaBuilder().ConTitulo("Escribir informe").ConPrioridad(2).ConEtiqueta("trabajo").Construir());
var factura = servicio.Crear(new TareaBuilder().ConTitulo("Pagar factura").ConPrioridad(1).Construir());
servicio.Iniciar(informe);
servicio.Completar(informe);
servicio.Deshacer();
servicio.Duplicar(factura);

Console.WriteLine("Por prioridad:");
Mostrar(servicio.Listar());
Console.WriteLine("Por título:");
Mostrar(servicio.Listar(new PorTitulo()));

var grupo = servicio.Agrupar("Hoy", new[] { informe, factura });
Console.WriteLine("Pendientes del grupo: " + grupo.Pendientes());
Console.WriteLine("Recorrido: " + string.Join(", ", grupo.Recorrer().Select(t => t.Titulo)));
