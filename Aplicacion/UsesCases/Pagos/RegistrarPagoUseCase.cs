using System;
using System.Threading.Tasks;
using Aplicacion.DTOs.Pago;
using AutoMapper;
using Azure;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Pagos
{
    public class RegistrarPagoUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegistrarPagoUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary>
        /// Registra un pago para una membresía.
        /// - Valida existencia de membresía y plan.
        /// - Valida que el usuario coincide con la membresía.
        /// - Verifica monto mínimo (puedes ajustar aquí la lógica).
        /// - Marca pago como "Confirmado" automáticamente para métodos online (opcional).
        /// - Si el pago queda confirmado, actualiza la membresía: Pagado=true, Estado="Activa", ajusta fechas y contador de renovaciones.
        /// - Crea notificación al usuario (y opcionalmente al admin).
        /// </summary>
        public async Task<PagoResponseDTO> Ejecutar(PagoCreateDTO dto)
        {
            // 1) Validaciones básicas
            var membresia = await _unitOfWork.Membresia.GetByIdAsync(dto.MembresiaId)
                            ?? throw new Exception("Membresía no encontrada.");

            if (membresia.UsuarioId != dto.UsuarioId)
                throw new Exception("La membresía no pertenece al usuario especificado.");

            var plan = await _unitOfWork.MembresiaPlan.GetByIdAsync(membresia.PlanId)
                       ?? throw new Exception("Plan de la membresía no encontrado.");

            // 2) Validar monto (puedes adaptar: exigir exacto o permitir parcial)
            if (dto.Monto < plan.Precio)
                throw new Exception($"El monto ingresado ({dto.Monto}) es menor que el precio del plan ({plan.Precio}).");

            // 3) Construir entidad Pago
            var pago = new Dominio.Entities.Pagos
            {
                Id = Guid.NewGuid(),
                UsuarioId = dto.UsuarioId,
                MembresiaId = dto.MembresiaId,
                Monto = dto.Monto,
                Metodo = dto.MetodoPago,
                FechaPago = DateTime.UtcNow,
                // Por defecto pendiente, se confirmará según política
                Estado = "Pendiente"
            };

            // 4) Política simple para confirmar pago automáticamente:
            //    Si el método es "Tarjeta" o "Online" asumimos confirmado (puedes cambiar).
            //    En un sistema real lo confirmarías via webhook del proveedor.
            var metodoLower = (pago.Metodo ?? string.Empty).ToLowerInvariant();
            if (metodoLower.Contains("tarjeta") || metodoLower.Contains("online") || metodoLower.Contains("stripe") || metodoLower.Contains("paypal"))
            {
                pago.Estado = "Confirmado";
            }

            // 5) Guardar pago
            await _unitOfWork.Pagos.AddAsync(pago);

            // 6) Si pago confirmado -> actualizar membresía
            if (pago.Estado == "Confirmado")
            {
                // Marcar membresía como pagada y activar
                membresia.Pagado = true;
                membresia.Estado = "Activa";

                // Ajustar fechas: si la membresía ya estaba activa y queremos extenderla, se puede:
                var now = DateTime.UtcNow;
                if (membresia.FechaFin > now)
                {
                    // extensión desde FechaFin
                    membresia.FechaInicio = membresia.FechaInicio; // mantiene inicio original
                    membresia.FechaFin = membresia.FechaFin.AddDays(plan.Duracion);
                }
                else
                {
                    // nueva activación desde hoy
                    membresia.FechaInicio = now;
                    membresia.FechaFin = now.AddDays(plan.Duracion);
                }

                membresia.NumeroRenovaciones += 1;
                membresia.UltimaRenovacion = DateTime.UtcNow;

                _unitOfWork.Membresia.Update(membresia);

                // Crear notificación al usuario
                var notificacion = new Dominio.Entities.Notificaciones
                {
                    Id = Guid.NewGuid(),
                    UsuarioId = pago.UsuarioId,
                    Titulo = "Pago confirmado",
                    Mensaje = $"Se confirmó tu pago de {pago.Monto:C}. Tu membresía está activa hasta {membresia.FechaFin:dd/MM/yyyy}.",
                    FechaCreacion = DateTime.UtcNow,
                    Leida = false
                };
                await _unitOfWork.Notificaciones.AddAsync(notificacion);
            }
            else
            {
                // Si queda pendiente, notificar al admin (opcional) y al usuario
                var notUsuario = new Dominio.Entities.Notificaciones
                {
                    Id = Guid.NewGuid(),
                    UsuarioId = pago.UsuarioId,
                    Titulo = "Pago registrado (pendiente)",
                    Mensaje = $"Se registró un pago de {pago.Monto:C} en estado pendiente. Será confirmado por el administrador.",
                    FechaCreacion = DateTime.UtcNow,
                    Leida = false
                };
                await _unitOfWork.Notificaciones.AddAsync(notUsuario);

                // opcional: notificar admin (puedes determinar adminId o enviar una notificación general)
            }

            // 7) Guardar todo en una transacción (UnitOfWork)
            await _unitOfWork.SaveChangesAsync();

            // 8) Mapear y devolver DTO de respuesta
            var result = _mapper.Map<PagoResponseDTO>(pago);
            return result;
        }
    }
}
