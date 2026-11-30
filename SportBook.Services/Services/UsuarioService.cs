using SportBook.Core.Entities;
using SportBook.Core.Exceptions;
using SportBook.Core.Interfaces;
using SportBook.Services.Interfaces;
using System.Net;

namespace SportBook.Services.Services
{
    public class UsuarioService : IUsuarioService
    {
        public readonly IUnitOfWork _unitOfWork;

        public UsuarioService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Usuario>> GetAllUsuariosAsync()
        {
            return await _unitOfWork.UsuarioRepository.GetAll();
        }

        public async Task<Usuario?> GetUsuarioByIdAsync(long id)
        {
            return await _unitOfWork.UsuarioRepository.GetById(id);
        }

        public async Task<string> InsertUsuario(Usuario usuario)
        {
            var usuarios =
                await _unitOfWork.UsuarioRepository.GetAll();

            if (usuarios.Any(x =>
                x.Email.Equals(
                    usuario.Email,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new BusinessException(
                    "El correo ya está registrado.",
                    HttpStatusCode.Conflict);
            }

            var rol = await _unitOfWork.RolRepository
                .GetById(usuario.IdRol);

            if (rol == null)
            {
                throw new BusinessException(
                    "El rol indicado no existe.");
            }

            await _unitOfWork.UsuarioRepository.Add(usuario);

            await _unitOfWork.SaveChangesAsync();

            return "OK";
        }

        public async Task<string> UpdateUsuario(Usuario usuario)
        {
            var usuarios =
                await _unitOfWork.UsuarioRepository.GetAll();

            if (usuarios.Any(x =>
                x.IdUsuario != usuario.IdUsuario &&
                x.Email.Equals(
                    usuario.Email,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new BusinessException(
                    "El correo ya está registrado.",
                    HttpStatusCode.Conflict);
            }

            _unitOfWork.UsuarioRepository.Update(usuario);

            await _unitOfWork.SaveChangesAsync();

            return "OK";
        }

        public async Task<string> CambiarRolUsuarioAsync(
            long id,
            long idRol)
        {
            var usuario =
                await _unitOfWork.UsuarioRepository.GetById(id);

            if (usuario == null)
            {
                throw new BusinessException(
                    "Usuario no encontrado.",
                    HttpStatusCode.NotFound);
            }

            var rol =
                await _unitOfWork.RolRepository.GetById(idRol);

            if (rol == null)
            {
                throw new BusinessException(
                    "El rol indicado no existe.");
            }

            usuario.IdRol = idRol;

            _unitOfWork.UsuarioRepository.Update(usuario);

            await _unitOfWork.SaveChangesAsync();

            return "OK";
        }
    }
}