using SportBook.Core.DTOs;
using SportBook.Core.Entities;
using Microsoft.AspNetCore.Identity;
using SportBook.Core.Exceptions;
using SportBook.Core.Interfaces;
using SportBook.Services.Interfaces;
using System.Net;

namespace SportBook.Services.Services
{
    public class SecurityService : ISecurityService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public SecurityService(
            IUnitOfWork unitOfWork,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<Usuario> GetLoginByCredentials(LoginDto login)
        {
            var usuarios =
                await _unitOfWork.UsuarioRepository.GetAll();

            var usuario = usuarios.FirstOrDefault(x =>
                x.Email.Equals(
                    login.Email.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (usuario == null || usuario.Activo != true)
            {
                throw new BusinessException(
                    "Credenciales incorrectas o cuenta inactiva.",
                    HttpStatusCode.Unauthorized);
            }

            var resultado =
                _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.Password,
                    login.Password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                throw new BusinessException(
                    "Credenciales incorrectas o cuenta inactiva.",
                    HttpStatusCode.Unauthorized);
            }

            var rol = await _unitOfWork.RolRepository.GetById(usuario.IdRol);

            if (rol == null)
            {
                throw new BusinessException(
                    "El rol del usuario no existe.",
                    HttpStatusCode.InternalServerError);
            }

            usuario.IdRolNavigation = rol;

            if (resultado ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.Password =
                    _passwordHasher.HashPassword(usuario, login.Password);

                _unitOfWork.UsuarioRepository.Update(usuario);

                await _unitOfWork.SaveChangesAsync();
            }

            return usuario;
        }

        public async Task RegisterUser(RegistrarUsuarioDto dto)
        {
            var usuarios =
                await _unitOfWork.UsuarioRepository.GetAll();

            var email = dto.Email.Trim().ToLowerInvariant();

            if (usuarios.Any(x =>
                x.Email.Equals(
                    email,
                    StringComparison.OrdinalIgnoreCase)))
            {
                throw new BusinessException(
                    "El correo ya está registrado.",
                    HttpStatusCode.Conflict);
            }

            var roles = await _unitOfWork.RolRepository.GetAll();

            var rol = roles.FirstOrDefault(x =>
                x.Nombre.Equals(
                    "CLIENTE",
                    StringComparison.OrdinalIgnoreCase));

            if (rol == null)
            {
                throw new BusinessException(
                    "No se encontró el rol CLIENTE.",
                    HttpStatusCode.InternalServerError);
            }

            var usuario = new Usuario
            {
                IdRol = rol.IdRol,
                Nombre = dto.Nombre.Trim(),
                Apellido = dto.Apellido.Trim(),
                Email = email,
                Telefono = dto.Telefono,
                Activo = true
            };

            usuario.Password =
                _passwordHasher.HashPassword(usuario, dto.Password);

            await _unitOfWork.UsuarioRepository.Add(usuario);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}