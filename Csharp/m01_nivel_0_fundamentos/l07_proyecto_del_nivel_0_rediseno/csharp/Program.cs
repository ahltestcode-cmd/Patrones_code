using Pedidos;

var pedido = new Pedido();
pedido.Agregar(new LineaPedido("Libro", 30m, 3));
pedido.Agregar(new LineaPedido("Cuaderno", 5m, 4));

var servicio = new ServicioPedidos(new DescuentoVolumen(), new PagoTarjeta(),
                                   new GeneradorRecibo(), new SalidaConsola());
servicio.Procesar(pedido);
