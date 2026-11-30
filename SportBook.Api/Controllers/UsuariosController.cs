
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SportBook.Api.Response;
using SportBook.Core.DTOs;
using SportBook.Core.Entities;
using SportBook.Core.Exceptions;
using SportBook.Services.Interfaces;
using SportBook.Services.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace SportBook.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IMapper _mapper;
        private readonly ILogger<UsuariosController> _logger;

        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        private readonly CrearUsuarioAdminDtoValidator _crearValidator;

        private readonly ActualizarUsuarioDtoValidator _actualizarValidator;

        private readonly CambiarRolUsuarioDtoValidator _cambiarRolValidator;

        public UsuariosController(
            IUsuarioService usuarioService,
            IMapper mapper,
            ILogger<UsuariosController> logger,
            CrearUsuarioAdminDtoValidator crearValidator,
            ActualizarUsuarioDtoValidator actualizarValidator,
            CambiarRolUsuarioDtoValidator cambiarRolValidator)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
            _logger = logger;

            _crearValidator = crearValidator;
            _actualizarValidator = actualizarValidator;
            _cambiarRolValidator = cambiarRolValidator;
        }

        // CONSULTAR TODOS LOS USUARIOS
        [HttpGet]
        public async Task<ActionResult> GetUsuarios()
        {
            try
            {
                var usuarios =
                    await _usuarioService.GetAllUsuariosAsync();

                var usuariosDto =
                    _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);

                return Ok(
                    new ApiResponse<IEnumerable<UsuarioDto>>(usuariosDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar los usuarios.");

                throw new Exception(
                    "Error inesperado al consultar los usuarios.", ex);
            }
        }

        // CONSULTAR USUARIO POR ID
        [HttpGet("{id:long}")]
        public async Task<ActionResult> GetUsuarioById(long id)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var usuario =
                    await _usuarioService.GetUsuarioByIdAsync(id);

                if (usuario == null)
                {
                    throw new BusinessException(
                        "Usuario no encontrado.",
                        HttpStatusCode.NotFound);
                }

                var usuarioDto =
                    _mapper.Map<UsuarioDto>(usuario);

                return Ok(
                    new ApiResponse<UsuarioDto>(usuarioDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar el usuario {Id}.", id);

                throw new Exception(
                    "Error inesperado al consultar el usuario.", ex);
            }
        }

        // REGISTRAR USUARIO
        [HttpPost]
        public async Task<ActionResult> InsertUsuario(
            [FromBody] CrearUsuarioAdminDto dto)
        {
            // Validar el DTO
            var validationResult =
                await _crearValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new BusinessException(
                    message: "Error de validación",
                    statusCode: HttpStatusCode.BadRequest,
                    details: validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }));
            }

            try
            {
                var usuario = new Usuario
                {
                    IdRol = dto.IdRol,
                    Nombre = dto.Nombre.Trim(),
                    Apellido = dto.Apellido.Trim(),
                    Email = dto.Email.Trim().ToLowerInvariant(),
                    Telefono = dto.Telefono,
                    Activo = dto.Activo
                };

                // Encriptar la contraseña
                usuario.Password =
                    _passwordHasher.HashPassword(usuario, dto.Password);

                var resultado =
                    await _usuarioService.InsertUsuario(usuario);

                if (resultado == "EMAIL_EXISTS")
                {
                    throw new BusinessException(
                        "El correo ya está registrado.",
                        HttpStatusCode.Conflict);
                }

                if (resultado == "ROLE_INVALID")
                {
                    throw new BusinessException(
                        "El rol indicado no existe.",
                        HttpStatusCode.BadRequest);
                }

                var respuesta =
                    _mapper.Map<UsuarioDto>(usuario);

                return StatusCode(
                    201,
                    new ApiResponse<UsuarioDto>(respuesta));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al registrar el usuario.");

                throw new Exception(
                    "Error inesperado al registrar el usuario.", ex);
            }
        }

        // ACTUALIZAR USUARIO
        [HttpPut("{id:long}")]
        public async Task<ActionResult> UpdateUsuario(
            long id,
            [FromBody] ActualizarUsuarioDto dto)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            // Validar el DTO
            var validationResult =
                await _actualizarValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new BusinessException(
                    message: "Error de validación",
                    statusCode: HttpStatusCode.BadRequest,
                    details: validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }));
            }

            try
            {
                var usuario =
                    await _usuarioService.GetUsuarioByIdAsync(id);

                if (usuario == null)
                {
                    throw new BusinessException(
                        "Usuario no encontrado.",
                        HttpStatusCode.NotFound);
                }

                usuario.Nombre = dto.Nombre.Trim();
                usuario.Apellido = dto.Apellido.Trim();
                usuario.Email = dto.Email.Trim().ToLowerInvariant();
                usuario.Telefono = dto.Telefono;
                usuario.Activo = dto.Activo;

                var resultado =
                    await _usuarioService.UpdateUsuario(usuario);

                if (resultado == "EMAIL_EXISTS")
                {
                    throw new BusinessException(
                        "El correo ya está registrado.",
                        HttpStatusCode.Conflict);
                }

                var respuesta =
                    _mapper.Map<UsuarioDto>(usuario);

                return Ok(
                    new ApiResponse<UsuarioDto>(respuesta));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al actualizar el usuario {Id}.", id);

                throw new Exception(
                    "Error inesperado al actualizar el usuario.", ex);
            }
        }

        // CAMBIAR ROL DE USUARIO
        [HttpPatch("{id:long}/rol")]
        public async Task<ActionResult> CambiarRol(
            long id,
            [FromBody] CambiarRolUsuarioDto dto)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            // Validar el DTO
            var validationResult =
                await _cambiarRolValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                throw new BusinessException(
                    message: "Error de validación",
                    statusCode: HttpStatusCode.BadRequest,
                    details: validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }));
            }

            try
            {
                var resultado =
                    await _usuarioService.CambiarRolUsuarioAsync(
                        id,
                        dto.IdRol);

                if (resultado == "USER_NOT_FOUND")
                {
                    throw new BusinessException(
                        "Usuario no encontrado.",
                        HttpStatusCode.NotFound);
                }

                if (resultado == "ROLE_INVALID")
                {
                    throw new BusinessException(
                        "El rol indicado no existe.",
                        HttpStatusCode.BadRequest);
                }

                var usuario =
                    await _usuarioService.GetUsuarioByIdAsync(id);

                var respuesta =
                    _mapper.Map<UsuarioDto>(usuario);

                return Ok(
                    new ApiResponse<UsuarioDto>(respuesta));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al cambiar el rol del usuario {Id}.", id);

                throw new Exception(
                    "Error inesperado al cambiar el rol.", ex);
            }
        }
    }
}
