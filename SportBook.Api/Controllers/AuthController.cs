using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SportBook.Api.Response;
using SportBook.Core.DTOs;
using SportBook.Core.Exceptions;
using SportBook.Services.Interfaces;
using SportBook.Services.Validators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SportBook.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        private readonly ISecurityService _securityService;

        private readonly RegistrarUsuarioDtoValidator _registroValidator;

        private readonly LoginDtoValidator _loginValidator;

        public AuthController(
            IConfiguration configuration,
            ISecurityService securityService,
            RegistrarUsuarioDtoValidator registroValidator,
            LoginDtoValidator loginValidator)
        {
            _configuration = configuration;
            _securityService = securityService;
            _registroValidator = registroValidator;
            _loginValidator = loginValidator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Registrar(
            [FromBody] RegistrarUsuarioDto dto)
        {
            var validation =
                await _registroValidator.ValidateAsync(dto);

            if (!validation.IsValid)
            {
                throw new BusinessException(
                    "Error de validación.",
                    System.Net.HttpStatusCode.BadRequest,
                    validation.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }));
            }

            await _securityService.RegisterUser(dto);

            return StatusCode(
                201,
                new ApiResponse<string>(
                    "Cuenta creada correctamente. Ya puedes iniciar sesión."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> IniciarSesion(
            [FromBody] LoginDto dto)
        {
            var validation =
                await _loginValidator.ValidateAsync(dto);

            if (!validation.IsValid)
            {
                throw new BusinessException(
                    "Error de validación.",
                    System.Net.HttpStatusCode.BadRequest,
                    validation.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    }));
            }

            var usuario =
                await _securityService.GetLoginByCredentials(dto);

            var token = GenerateToken(usuario);

            var respuesta = new LoginRespuestaDto
            {
                Token = token,
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Rol = usuario.IdRolNavigation.Nombre
            };

            return Ok(
                new ApiResponse<LoginRespuestaDto>(respuesta));
        }

        private string GenerateToken(
            SportBook.Core.Entities.Usuario usuario)
        {
            var secretKey =
                _configuration["Authentication:SecretKey"];

            if (string.IsNullOrWhiteSpace(secretKey) ||
                Encoding.UTF8.GetByteCount(secretKey) < 32)
            {
                throw new InvalidOperationException(
                    "Authentication:SecretKey debe tener al menos 32 bytes.");
            }

            var symmetricSecurityKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey));

            var signingCredentials =
                new SigningCredentials(
                    symmetricSecurityKey,
                    SecurityAlgorithms.HmacSha256);

            var header = new JwtHeader(signingCredentials);

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.IdUsuario.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    usuario.Email),

                new Claim(
                    ClaimTypes.Email,
                    usuario.Email),

                new Claim(
                    ClaimTypes.Role,
                    usuario.IdRolNavigation.Nombre)
            };

            var payload = new JwtPayload(
                issuer: _configuration["Authentication:Issuer"],
                audience: _configuration["Authentication:Audience"],
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(120)
            );

            var token = new JwtSecurityToken(header, payload);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
