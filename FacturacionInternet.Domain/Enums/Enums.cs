namespace FacturacionInternet.Domain.Enums;

public enum EstadoCliente { Activo = 1, Suspendido = 2, Inactivo = 3 }

public enum EstadoContrato { Activo = 1, Suspendido = 2, Cancelado = 3 }

public enum EstadoFactura { Pendiente = 1, Parcial = 2, Pagada = 3, Vencida = 4 }

public enum MetodoPago { Efectivo = 1, Tarjeta = 2, Transferencia = 3 }
