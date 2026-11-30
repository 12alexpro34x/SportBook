using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportBook.Api.Response;
using SportBook.Core.DTOs;
using SportBook.Services.Interfaces;

namespace SportBook.Api.Controllers
{
    [ApiController]
    [Route("api/disponibilidad")]
    [AllowAnonymous]
    public class DisponibilidadController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        private readonly ILogger<DisponibilidadController> _logger;

        public DisponibilidadController(
            IReservaService reservaService,
            ILogger<DisponibilidadController> logger)
        {
            _reservaService = reservaService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> GetDisponibilidad(
            [FromQuery] DateOnly fecha)
        {
            if (fecha < DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(
                    new ApiResponse<string>(
                        "La fecha no puede ser anterior a hoy."));
            }

            try
            {
                var resultado =
                    await _reservaService.GetDisponibilidadAsync(fecha);

                return Ok(
                    new ApiResponse<IEnumerable<DisponibilidadDto>>(
                        resultado));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al consultar la disponibilidad.");

                throw;
            }
        }
    }
}
