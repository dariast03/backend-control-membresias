using Aplicacion.DTOs.User;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Usuarios
{
    public class ListarUsuariosUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ListarUsuariosUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserResponseDTO>> Ejecutar()
        {
            var usuarios = await _unitOfWork.Usuarios.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseDTO>>(usuarios);
        }

        public async Task<UserResponseDTO> EjecutarPorId(Guid id)
        {
            var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado");

            return _mapper.Map<UserResponseDTO>(usuario);
        }
    }
}
