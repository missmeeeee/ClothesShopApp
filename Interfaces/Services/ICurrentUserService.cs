using Interfaces.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Services
{
    public interface ICurrentUserService
    {
        UserDTO? CurrentUser { get; }

        // Идентификатор
        int? UserId { get; }
        int? BuyerId { get; }
        int? WorkerId { get; }
        int? AdministratorId { get; }

        // Состояние авторизации
        bool IsAuthenticated { get; }

        // Проверка ролей
        bool IsBuyer { get; }

        bool IsWorker { get; }

        bool IsAdministrator { get; }

        // Событие изменения пользователя
        event EventHandler? UserChanged;

        // Вход в аккаунт
        void SignIn(UserDTO user);

        // Выход из аккаунта
        void SignOut();
    }
}
