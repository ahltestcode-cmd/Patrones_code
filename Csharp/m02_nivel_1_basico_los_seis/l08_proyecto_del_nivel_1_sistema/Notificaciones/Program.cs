using Notificaciones;

var mensaje = new MensajeBuilder()
    .ConAsunto("Pedido enviado")
    .ConCuerpo("Tu pedido 42 va en camino")
    .ConCorreo("ana@example.com")
    .ConTelefono("600123456")
    .ConPrioridad("alta")
    .Construir();

var auditoria = new RegistroAuditoria();
var contador = new ContadorEnvios();

var creador = new CreadorCorreo(new FormatoPlano());
var correo = new ServicioNotificaciones(creador);
correo.Suscribir(auditoria);
correo.Suscribir(contador);
Console.WriteLine(correo.Enviar(mensaje));

creador.CambiarFormato(new FormatoHtml());
Console.WriteLine(correo.Enviar(mensaje));

var sms = new ServicioNotificaciones(new CreadorSms());
sms.Suscribir(auditoria);
sms.Suscribir(contador);
Console.WriteLine(sms.Enviar(mensaje));

Console.WriteLine($"Envios: {contador.Total}");
Console.WriteLine($"Auditoria: {auditoria.Lineas.Count}");
