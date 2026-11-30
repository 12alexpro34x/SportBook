using System;
using System.Collections.Generic;
using System.Text;
using SportBook.Core.DTOs;
using SportBook.Core.Entities;

namespace SportBook.Services.Interfaces
{
    public interface ISecurityService
    {
        Task<Usuario> GetLoginByCredentials(LoginDto login);

        Task RegisterUser(RegistrarUsuarioDto usuario);
    }
}
