using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<string> ARepasar(Dictionary<string, int> notas, int minimo = 2)
    {
        return notas
            .Where(par => par.Value < minimo)
            .OrderBy(par => par.Value)
            .Select(par => par.Key)
            .ToList();
    }

    static void Main()
    {
        var notas = new Dictionary<string, int>
        {
            ["Singleton"] = 3,
            ["Strategy"] = 3,
            ["Decorator"] = 2,
            ["Visitor"] = 1,
            ["Event Sourcing"] = 0,
        };
        Console.WriteLine("Repasar primero: " + string.Join(", ", ARepasar(notas)));
        // Repasar primero: Event Sourcing, Visitor
    }
}
