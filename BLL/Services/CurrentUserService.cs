using Interfaces.DTO;
using Interfaces.Services;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        public UserDTO? CurrentUser { get; private set; }

        #region Идентификаторы

        public int? UserId => CurrentUser?.UserId;

        public int? BuyerId => CurrentUser?.BuyerId;

        public int? WorkerId => CurrentUser?.WorkerId;

        public int? AdministratorId => CurrentUser?.AdministratorId;

        #endregion

        public bool IsAuthenticated => CurrentUser != null;

        #region Роли
        public bool IsBuyer => CurrentUser?.Role == UserRole.Buyer;

        public bool IsWorker => CurrentUser?.Role == UserRole.Worker;

        public bool IsAdministrator => CurrentUser?.Role == UserRole.Administrator;

        #endregion

        public event EventHandler? UserChanged;

        /// <summary>
        /// Установка текущего пользователя
        /// </summary>
        public void SignIn(UserDTO user)
        {
            ArgumentNullException.ThrowIfNull(user);

            CurrentUser = user;

            UserChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Выход из аккаунта
        /// </summary>
        public void SignOut()
        {
            if (CurrentUser == null) { return; }

            CurrentUser = null;

            UserChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
