using System;
using System.Collections.Generic;
using System.Diagnostics;

public class Caja
{
    public List<int> Items = new List<int>();

    public Caja Clonar()
    {
        var c = (Caja)MemberwiseClone();
        c.Items = new List<int>(Items);
        return c;
    }
}

public class Programa
{
    public static void Main()
    {
        var original = new Caja();
        original.Items.AddRange(new[] { 1, 2 });
        var clon = original.Clonar();
        clon.Items.Add(3);

        Debug.Assert(clon.Items.Count == 3);
        Debug.Assert(original.Items.Count == 2);
        Debug.Assert(!ReferenceEquals(original, clon));
        Console.WriteLine("OK"); // OK
    }
}
