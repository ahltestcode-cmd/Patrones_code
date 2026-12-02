using System;
using System.IO;
using System.Linq;

public static class PruebasArchivo
{
    public static void ProbarArchivo()
    {
        string ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            new ServicioTareas(new RepositorioArchivo(ruta)).Crear("Persistir");

            var otro = new ServicioTareas(new RepositorioArchivo(ruta));
            var titulos = otro.Pendientes().Select(t => t.Titulo).ToList();
            if (titulos.Count != 1 || titulos[0] != "Persistir")
                throw new Exception("No persistió");
            Console.WriteLine("Archivo OK");
        }
        finally
        {
            if (File.Exists(ruta)) File.Delete(ruta);
        }
    }
}
