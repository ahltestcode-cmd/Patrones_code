from pedidos import (DescuentoVolumen, GeneradorRecibo, LineaPedido, Pedido,
                     PagoTarjeta, SalidaConsola, ServicioPedidos)

pedido = Pedido()
pedido.agregar(LineaPedido("Libro", 30, 3))
pedido.agregar(LineaPedido("Cuaderno", 5, 4))

servicio = ServicioPedidos(DescuentoVolumen(), PagoTarjeta(),
                           GeneradorRecibo(), SalidaConsola())
servicio.procesar(pedido)
