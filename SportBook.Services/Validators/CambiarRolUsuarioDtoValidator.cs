using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using SportBook.Core.DTOs;

namespace SportBook.Services.Validators
{
    public class CambiarRolUsuarioDtoValidator
        : AbstractValidator<CambiarRolUsuarioDto>
    {
        public CambiarRolUsuarioDtoValidator()
        {
            RuleFor(x => x.IdRol)
                .GreaterThan(0)
                .WithMessage("El ID del rol debe ser mayor que cero.");
        }
    }
}

