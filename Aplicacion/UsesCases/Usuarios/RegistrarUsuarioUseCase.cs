using Aplicacion.DTOs.User;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Usuarios
{
    public class RegistrarUsuarioUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public RegistrarUsuarioUseCase(IUnitOfWork unitOfWork, IAuthService authService, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _authService = authService;
            _mapper = mapper;
        }

        public async Task<UserResponseDTO> Ejecutar(UserCreateDTO dto)
        {
            if (await _unitOfWork.Usuarios.ExistsByEmailAsync(dto.Email))
                throw new Exception("El correo ya está registrado.");

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = _authService.HashPassword(dto.Password);
            user.FechaRegistro = DateTime.UtcNow;

            await _unitOfWork.Usuarios.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var role = await _unitOfWork.Roles.GetByNombreAsync("Usuario");
            if (role != null)
            {
                user.Roles = new List<UserRole>
                {
                    new UserRole { RoleId = role.Id, UserId = user.Id }
                };
                await _unitOfWork.SaveChangesAsync();
            }

            return _mapper.Map<UserResponseDTO>(user);
        }
    }
}
