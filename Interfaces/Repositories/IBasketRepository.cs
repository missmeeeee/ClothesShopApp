using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Repositories
{
    public interface IBasketRepository
    {
        Task<List<BasketsClothe>> GetBasketAsync(int buyerid);

        // Изменение товаров в корзине
        Task UpdateQuantityAsync(int buyerId, int basketId, int quantity);

        Task RemoveAsync(int buyerId, int basketId);
    }
}
