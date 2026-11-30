using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using SportBook.Core.DTOs;

namespace SportBook.Services.Validators
{
    public class CanchaDtoValidator : AbstractValidator<CanchaDto>
    {
        public CanchaDtoValidator()
        {
            RuleFor(x => x.IdTipoCancha)
                .GreaterThan(0)
                .WithMessage("El tipo de cancha es obligatorio.");

            RuleFor(x => x.Nombre)
                .NotEmpty()
                .WithMessage("El nombre de la cancha es obligatorio.")
                .MaximumLength(60)
                .WithMessage("El nombre no puede superar los 60 caracteres.");

            RuleFor(x => x.Capacidad)
                .GreaterThan(0)
                .WithMessage("La capacidad debe ser mayor que cero.");

            RuleFor(x => x.PrecioHora)
                .GreaterThan(0)
                .WithMessage("El precio por hora debe ser mayor que cero.");
        }
    }
}
