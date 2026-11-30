using System;
using System.Collections.Generic;
using System.Text;
    using FluentValidation;
using SportBook.Core.DTOs;

namespace SportBook.Services.Validators
{
    public class CrearUsuarioAdminDtoValidator
        : AbstractValidator<CrearUsuarioAdminDto>
    {
        public CrearUsuarioAdminDtoValidator()
        {
            RuleFor(x => x.IdRol)
                .GreaterThan(0)
                .WithMessage("Debe seleccionar un rol válido.");

            RuleFor(x => x.Nombre)
                .NotEmpty()
                .WithMessage("El nombre es obligatorio.")
                .MaximumLength(50)
                .WithMessage("El nombre no puede superar los 50 caracteres.");

            RuleFor(x => x.Apellido)
                .NotEmpty()
                .WithMessage("El apellido es obligatorio.")
                .MaximumLength(50)
                .WithMessage("El apellido no puede superar los 50 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("El correo es obligatorio.")
                .EmailAddress()
                .WithMessage("El correo electrónico no es válido.")
                .MaximumLength(100)
                .WithMessage("El correo no puede superar los 100 caracteres.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("La contraseña es obligatoria.")
                .MinimumLength(8)
                .WithMessage("La contraseña debe tener al menos 8 caracteres.")
                .MaximumLength(100)
                .WithMessage("La contraseña no puede superar los 100 caracteres.");

            RuleFor(x => x.Telefono)
                .MaximumLength(20)
                .WithMessage("El teléfono no puede superar los 20 caracteres.");
        }
    }
}

