using Aplicacion.DTOs.User;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Usuarios
{
    public class LoginUsuarioUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public LoginUsuarioUseCase(IUnitOfWork unitOfWork, IAuthService authService, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _authService = authService;
            _mapper = mapper;
        }

        public async Task<string> Ejecutar(UserLoginDTO dto)
        {
            var user = await _unitOfWork.Usuarios.GetByEmailAsync(dto.Email);

            if (user == null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
                throw new Exception("Credenciales incorrectas.");

            return _authService.GenerateJwtToken(user);
        }
    }
}
