using Aplicacion.DTOs.Membresia;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Membresias
{
    public class SolicitarMembresiaUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SolicitarMembresiaUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<MembresiaResponseDTO> Ejecutar(MembresiaCreateDTO dto)
        {
            // 🔹 Verificar que el plan exista
            var plan = await _unitOfWork.MembresiaPlan.GetByIdAsync(dto.PlanId)
                       ?? throw new Exception("Plan de membresía no encontrado.");

            // verificar que el usuario exista en socios
            var socio = await _unitOfWork.Socios.GetByUserIdAsync(dto.UsuarioId);

            if (socio == null)
            {
                throw new Exception("El usuario no es un socio registrado.");
            }

            // 🔹 Duración: si tu plan está en meses (usamos AddMonths)
            var fechaInicio = DateTime.UtcNow;
            var fechaFin = fechaInicio.AddMonths(plan.Duracion);

            // 🔹 Determinar si requiere pago
            bool requierePago = plan.Precio > 0;

            // 🔹 Crear la membresía
            var membresia = new Membresia
            {
                Id = Guid.NewGuid(),
                UsuarioId = dto.UsuarioId,
                PlanId = dto.PlanId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = requierePago ? "Activa" : "Activa",
                Pagado = !requierePago ? true : true, // ya se pagó o no aplica
                NumeroRenovaciones = 0
            };

            // 🔹 Si el plan tiene costo, crear un pago automático “Completado”
            if (requierePago)
            {
                membresia.Pagos = new List<Dominio.Entities.Pagos>
                {
                    new Dominio.Entities.Pagos
                    {
                        Id = Guid.NewGuid(),
                        UsuarioId = dto.UsuarioId,
                        Monto = plan.Precio,
                        Metodo = "Online",
                        FechaPago = DateTime.UtcNow,
                        Estado = "Completado",
                        Referencia = $"Pago automático del plan {plan.Nombre}"
                    }
                };
            }

            // 🔹 Guardar la membresía
            await _unitOfWork.Membresia.AddAsync(membresia);
            await _unitOfWork.SaveChangesAsync();

            // 🔹 Crear una notificación informativa
            var notificacion = new Dominio.Entities.Notificaciones
            {
                Id = Guid.NewGuid(),
                UsuarioId = dto.UsuarioId,
                Titulo = "Membresía activada",
                Mensaje = $"Tu membresía '{plan.Nombre}' fue activada exitosamente. Vence el {fechaFin:dd/MM/yyyy}.",
                FechaCreacion = DateTime.UtcNow,
                Leida = false
            };

            await _unitOfWork.Notificaciones.AddAsync(notificacion);
            await _unitOfWork.SaveChangesAsync();

            // 🔹 Retornar DTO
            return _mapper.Map<MembresiaResponseDTO>(membresia);
        }
    }
}
