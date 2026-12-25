using Interfaces.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Services
{
    public interface IAuthService
    {
        /// <summary>
        /// Авторизация пользователя
        /// </summary>
        Task<UserDTO> LoginAsync(LoginDTO loginDTO);

        /// <summary>
        /// Регистрация пользователя
        /// </summary>
        Task<UserDTO> RegisterAsync(RegistrationDTO registrationDTO);
    }
}
