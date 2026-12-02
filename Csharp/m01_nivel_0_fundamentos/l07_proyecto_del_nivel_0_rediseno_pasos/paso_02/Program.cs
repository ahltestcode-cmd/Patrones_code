using Pedidos;

var pedido = new Pedido();
pedido.Agregar(new LineaPedido("Libro", 30m, 2));
pedido.Agregar(new LineaPedido("Lapiz", 1.5m, 10));
Console.WriteLine($"Subtotal: {pedido.Subtotal}");
