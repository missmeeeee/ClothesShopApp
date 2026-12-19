using Interfaces.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Services
{
    public interface IBasketService
    {
        Task<List<BasketItemDTO>> GetBasketAsync(int buyerId);

        Task AddToBasketAsync(int buyerId, int clothesParamsId);

        Task UpdateQuantityAsync(int buyerId, int basketId, int quantity);

        Task RemoveAsync(int buyerId, int basketId);

        Task ClearBasketAsync(int buyerId);
    }
}
