
using AutoMapper;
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
    public class CanchasController : ControllerBase
    {
        private readonly ICanchaService _canchaService;
        private readonly IMapper _mapper;
        private readonly CanchaDtoValidator _canchaValidator;
        private readonly ILogger<CanchasController> _logger;

        public CanchasController(
            ICanchaService canchaService,
            IMapper mapper,
            CanchaDtoValidator canchaValidator,
            ILogger<CanchasController> logger)
        {
            _canchaService = canchaService;
            _mapper = mapper;
            _canchaValidator = canchaValidator;
            _logger = logger;
        }

        // CONSULTAR TODAS LAS CANCHAS
        [HttpGet]
        public async Task<ActionResult> GetCanchas()
        {
            try
            {
                var canchas =
                    await _canchaService.GetAllCanchasAsync();

                var canchasDto =
                    _mapper.Map<IEnumerable<CanchaDto>>(canchas);

                return Ok(
                    new ApiResponse<IEnumerable<CanchaDto>>(canchasDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar las canchas.");

                throw new Exception(
                    "Error inesperado al consultar las canchas.", ex);
            }
        }

        // CONSULTAR CANCHA POR ID
        [HttpGet("{id:long}")]
        public async Task<ActionResult> GetCanchaById(long id)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var cancha =
                    await _canchaService.GetCanchaByIdAsync(id);

                if (cancha == null)
                {
                    throw new BusinessException(
                        "Cancha no encontrada.",
                        HttpStatusCode.NotFound);
                }

                var canchaDto =
                    _mapper.Map<CanchaDto>(cancha);

                return Ok(
                    new ApiResponse<CanchaDto>(canchaDto));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al consultar la cancha {Id}.", id);

                throw new Exception(
                    "Error inesperado al consultar la cancha.", ex);
            }
        }

        // REGISTRAR CANCHA
        [HttpPost]
        public async Task<ActionResult> InsertCancha(
            [FromBody] CanchaDto canchaDto)
        {
            // Validar el DTO
            var validationResult =
                await _canchaValidator.ValidateAsync(canchaDto);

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
                var cancha =
                    _mapper.Map<Cancha>(canchaDto);

                cancha.IdCancha = 0;
                cancha.Activa = true;

                var resultado =
                    await _canchaService.InsertCancha(cancha);

                if (!resultado)
                {
                    throw new BusinessException(
                        "El tipo de cancha no existe.",
                        HttpStatusCode.BadRequest);
                }

                var respuesta =
                    _mapper.Map<CanchaDto>(cancha);

                return CreatedAtAction(
                    nameof(GetCanchaById),
                    new { id = cancha.IdCancha },
                    new ApiResponse<CanchaDto>(respuesta));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al registrar la cancha.");

                throw new Exception(
                    "Error inesperado al registrar la cancha.", ex);
            }
        }

        // ACTUALIZAR CANCHA
        [HttpPut("{id:long}")]
        public async Task<ActionResult> UpdateCancha(
            long id,
            [FromBody] CanchaDto canchaDto)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            if (canchaDto.IdCancha != 0 &&
                canchaDto.IdCancha != id)
            {
                throw new BusinessException(
                    "El ID de la cancha no coincide.",
                    HttpStatusCode.BadRequest);
            }

            // Validar el DTO
            var validationResult =
                await _canchaValidator.ValidateAsync(canchaDto);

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
                var cancha =
                    await _canchaService.GetCanchaByIdAsync(id);

                if (cancha == null)
                {
                    throw new BusinessException(
                        "Cancha no encontrada.",
                        HttpStatusCode.NotFound);
                }

                _mapper.Map(canchaDto, cancha);

                cancha.IdCancha = id;

                var resultado =
                    await _canchaService.UpdateCancha(cancha);

                if (!resultado)
                {
                    throw new BusinessException(
                        "El tipo de cancha no existe.",
                        HttpStatusCode.BadRequest);
                }

                var respuesta =
                    _mapper.Map<CanchaDto>(cancha);

                return Ok(
                    new ApiResponse<CanchaDto>(respuesta));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al actualizar la cancha {Id}.", id);

                throw new Exception(
                    "Error inesperado al actualizar la cancha.", ex);
            }
        }

        // CAMBIAR ESTADO DE CANCHA
        [HttpPatch("{id:long}/estado")]
        public async Task<ActionResult> CambiarEstadoCancha(
            long id,
            [FromBody] CambiarEstadoCanchaDto dto)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var cancha =
                    await _canchaService.GetCanchaByIdAsync(id);

                if (cancha == null)
                {
                    throw new BusinessException(
                        "Cancha no encontrada.",
                        HttpStatusCode.NotFound);
                }

                cancha.Activa = dto.Activa;

                var resultado =
                    await _canchaService.UpdateCancha(cancha);

                if (!resultado)
                {
                    throw new BusinessException(
                        "No se pudo actualizar la cancha.");
                }

                return Ok(
                    new ApiResponse<string>(
                        dto.Activa
                            ? "Cancha activada correctamente."
                            : "Cancha desactivada correctamente."));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al cambiar el estado de la cancha {Id}.", id);

                throw new Exception(
                    "Error inesperado al cambiar el estado.", ex);
            }
        }

        // ELIMINAR CANCHA
        [HttpDelete("{id:long}")]
        public async Task<ActionResult> DeleteCancha(long id)
        {
            if (id <= 0)
            {
                throw new BusinessException(
                    "El ID debe ser mayor que cero.",
                    HttpStatusCode.BadRequest);
            }

            try
            {
                var cancha =
                    await _canchaService.GetCanchaByIdAsync(id);

                if (cancha == null)
                {
                    throw new BusinessException(
                        "Cancha no encontrada.",
                        HttpStatusCode.NotFound);
                }

                await _canchaService.DeleteCancha(id);

                return Ok(
                    new ApiResponse<string>(
                        "Cancha eliminada correctamente."));
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error al eliminar la cancha {Id}.", id);

                throw new Exception(
                    "Error inesperado al eliminar la cancha.", ex);
            }
        }
    }
}
