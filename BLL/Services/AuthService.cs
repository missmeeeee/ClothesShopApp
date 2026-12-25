using Domain.Entities;
using Domain.Enums;
using Interfaces.DTO;
using Interfaces.Repositories;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IDbRepository _db;
        private readonly IPasswordService _passwordService;

        public AuthService(IDbRepository db, IPasswordService passwordService)
        {
            _db = db;
            _passwordService = passwordService;
        }

        /// <summary>
        /// Авторизация
        /// </summary>
        public async Task<UserDTO> LoginAsync(LoginDTO loginDTO)
        {
            ValidateLogin(loginDTO);

            string login = loginDTO.Login.Trim();

            // Поиск пользователя
            var user = await _db.Users.FirstOrDefaultAsync(user => user.Login == login);

            if (user == null)
            {
                throw new InvalidOperationException(
                    "Неверный логин или пароль");
            }

            bool isPasswordValid = await Task.Run(() => _passwordService.VerifyPassword(loginDTO.Password, user.PasswordHash));

            // Проверка аккаунта
            if (!isPasswordValid || !user.IsActive)
            {
                throw new InvalidOperationException(
                    "Неверный логин или пароль");
            }

            return MapToUserDTO(user);
        }

        /// <summary>
        /// Регистрация
        /// </summary>
        public async Task<UserDTO> RegisterAsync(RegistrationDTO registrationDTO)
        {
            ValidateRegistration(registrationDTO);

            string login = registrationDTO.Login.Trim();

            var existingUser = await _db.Users.FirstOrDefaultAsync(user => user.Login == login);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Пользователь с таким логином уже существует");
            }

            // Хеширование пароля
            string passwordHash = await Task.Run(() => _passwordService.HashPassword(registrationDTO.Password));

            // Создание пользователя
            var user = new User
            {
                Login = login,
                PasswordHash = passwordHash,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Создание покупателя
            var buyer = new Buyer
            {
                Name = registrationDTO.Name.Trim(),
                Surname = registrationDTO.Surname?.Trim(),
                Email = registrationDTO.Email?.Trim(),
                Phone = registrationDTO.Phone?.Trim(),

                User = user
            };

            // Добавление покупателя и связанного пользователя
            _db.Buyers.Create(buyer);

            await _db.SaveAsync();

            return MapToUserDTO(user);
        }

        #region Валидация
        /// <summary>
        /// Валидация при регистрации
        /// </summary>
        private static void ValidateRegistration(
            RegistrationDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Login))
            {
                throw new ArgumentException("Введите логин");
            }

            if (dto.Login.Trim().Length < 3)
            {
                throw new ArgumentException(
                    "Логин должен содержать минимум 3 символа");
            }

            if (dto.Login.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Логин не должен превышать 100 символов");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ArgumentException("Введите пароль");
            }

            if (dto.Password.Length < 15)
            {
                throw new ArgumentException(
                    "Пароль должен содержать минимум 15 символов");
            }

            if (dto.Password.Length > 128)
            {
                throw new ArgumentException(
                    "Пароль не должен превышать 128 символов");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Введите имя");
            }

            if (dto.Name.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Имя не должно превышать 100 символов");
            }

            if (dto.Surname?.Length > 100)
            {
                throw new ArgumentException(
                    "Фамилия не должна превышать 100 символов");
            }

            if (dto.Phone?.Length > 30)
            {
                throw new ArgumentException(
                    "Некорректный номер телефона");
            }

            if (dto.Email?.Length > 255)
            {
                throw new ArgumentException(
                    "Слишком длинный адрес электронной почты");
            }
        }

        /// <summary>
        /// Валидация данных авторизации
        /// </summary>
        private static void ValidateLogin(LoginDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Login))
            {
                throw new ArgumentException("Введите логин");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ArgumentException("Введите пароль");
            }

            if (dto.Login.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Логин не должен превышать 100 символов");
            }

            if (dto.Password.Length > 128)
            {
                throw new ArgumentException(
                    "Пароль не должен превышать 128 символов");
            }
        }
        #endregion

        /// <summary>
        /// Преобразование сущности User в UserDTO
        /// </summary>
        private static UserDTO MapToUserDTO(User user)
        {
            var userDTO = new UserDTO
            {
                UserId = user.UserId,
                Login = user.Login,
                CreatedAt = user.CreatedAt
            };

            // Проверка количества связанных ролей
            int roleCount =
                (user.Buyer != null ? 1 : 0) +
                (user.Worker != null ? 1 : 0) +
                (user.Administrator != null ? 1 : 0);

            if (roleCount != 1)
            {
                throw new InvalidOperationException(
                    "Некорректная роль пользователя");
            }


            // Покупатель
            if (user.Buyer != null)
            {
                userDTO.BuyerId = user.Buyer.BuyerId;
                userDTO.Name = user.Buyer.Name;
                userDTO.Surname = user.Buyer.Surname;
                userDTO.Email = user.Buyer.Email;
                userDTO.Phone = user.Buyer.Phone;

                userDTO.Role = UserRole.Buyer;
            }

            // Работник
            else if (user.Worker != null)
            {
                userDTO.WorkerId = user.Worker.WorkerId;
                userDTO.Name = user.Worker.Name;
                userDTO.Surname = user.Worker.Surname;

                userDTO.Role = UserRole.Worker;
            }

            // Администратор
            else if (user.Administrator != null)
            {
                userDTO.AdministratorId = user.Administrator.AdministratorId;

                userDTO.Name = user.Administrator.Name;

                userDTO.Surname = user.Administrator.Surname;

                userDTO.Role = UserRole.Administrator;
            }

            return userDTO;
        }
    }
}
