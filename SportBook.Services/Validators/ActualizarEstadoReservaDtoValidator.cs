using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using SportBook.Core.DTOs;

namespace SportBook.Services.Validators
{
    public class ActualizarEstadoReservaDtoValidator
        : AbstractValidator<ActualizarEstadoReservaDto>
    {
        public ActualizarEstadoReservaDtoValidator()
        {
            RuleFor(x => x.IdEstado)
                .GreaterThan(0)
                .WithMessage("El ID del estado debe ser mayor que cero.");
        }
    }
}
