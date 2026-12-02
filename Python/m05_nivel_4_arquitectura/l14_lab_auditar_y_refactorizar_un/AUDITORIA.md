# Auditoría de la tienda

| Antipatrón | Dónde (antes) | Olor que lo delataba | Remedio aplicado | Estado |
|---|---|---|---|---|
| Spaghetti | `GestorTienda.procesar`: if anidados | 3 niveles de anidación; un cliente nuevo obligaba a editar el método | Cláusulas de guarda + Strategy (`PoliticaDescuento`) | Resuelto |
| God Object | `GestorTienda` | Un método validaba, calculaba, guardaba y avisaba | `ServicioPedidos` coordina; `RepositorioPedidos` y `Notificador` hacen el resto | Resuelto |
| Abuso de Singleton | `Registro.obtener()` | Estado global, dependencia oculta, pruebas que reiniciaban el singleton | Instancias creadas en `main` / `Program.cs` e inyectadas por constructor | Resuelto |
