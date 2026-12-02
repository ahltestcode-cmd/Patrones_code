var servicio = new ServicioAgenda(new RepositorioMemoria());
servicio.Agregar("Ana", "ana@x.com");
Console.WriteLine(servicio.Listar().Count);
