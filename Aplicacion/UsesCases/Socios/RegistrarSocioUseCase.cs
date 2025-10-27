using Aplicacion.DTOs.Socio;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Socios
{
    public class RegistrarSocioUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegistrarSocioUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SocioResponseDTO> Ejecutar(SocioCreateDTO dto)
        {
            // 1️⃣ Validar existencia del usuario
            var user = await _unitOfWork.Usuarios.GetByIdAsync(dto.UserId);
            if (user == null)
                throw new Exception("El usuario no existe.");

            // 2️⃣ Verificar que no sea ya socio
            var socioExistente = await _unitOfWork.Socios.GetByUsuarioIdAsync(dto.UserId);
            if (socioExistente != null)
                throw new Exception("El usuario ya está registrado como socio.");

            // 3️⃣ Crear socio
            var socio = new Socio
            {
                UserId = dto.UserId,
                Profesion = dto.Profesion,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono,
                EstadoSocio = "Activo"
            };

            await _unitOfWork.Socios.AddAsync(socio);

            // 4️⃣ Crear membresía inicial
            var plan = await _unitOfWork.MembresiaPlan.GetByIdAsync(dto.MembresiaPlanId);
            if (plan == null)
                throw new Exception("El plan de membresía no existe.");

            var fechaInicio = DateTime.UtcNow;
            var fechaFin = fechaInicio.AddMonths(plan.Duracion);

            var membresia = new Membresia
            {
                Socio = socio,
                Plan = plan,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Estado = "Activa"
            };

            await _unitOfWork.Membresia.AddAsync(membresia);

            // 5️⃣ Cambiar el rol del usuario a "Socio"
            var rolSocio = await _unitOfWork.Roles.GetByNombreAsync("Socio");
            if (rolSocio != null)
            {
                user.Roles.Clear(); // limpia roles previos
                user.Roles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = rolSocio.Id
                });
            }

            await _unitOfWork.SaveChangesAsync();

            // 6️⃣ Retornar DTO
            return _mapper.Map<SocioResponseDTO>(socio);
        }
    }
}
