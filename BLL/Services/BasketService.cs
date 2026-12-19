using Domain.Entities;
using Interfaces.DTO;
using Interfaces.Repositories;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL.Services
{
    public class BasketService : IBasketService
    {
        private readonly IDbRepository _db;

        public BasketService(IDbRepository db) { _db = db; }

        /// <summary>
        /// Добавить товар в корзину
        /// </summary>
        public async Task AddToBasketAsync(int buyerId, int clothesParamsId)
        {
            var product = await _db.ClothesParams.GetByIdAsync(clothesParamsId);

            if (product == null) { throw new InvalidOperationException("Товар не найден"); }

            if (!product.Clothes.IsActive) { throw new InvalidOperationException("Товар снят с продажи"); }

            if (product.Quantity <= 0) { throw new InvalidOperationException("Товар закончился"); }

            var basketItem = await _db.Baskets
                .FirstOrDefaultAsync(item =>
                    item.BuyerId == buyerId &&
                    item.ClothesParamsId == clothesParamsId);

            if (basketItem == null)
            {
                var newItem = new BasketsClothe
                {
                    BuyerId = buyerId,
                    ClothesParamsId = clothesParamsId,
                    Quantity = 1
                };

                _db.Baskets.Create(newItem);
            }
            else
            {
                if (basketItem.Quantity >= product.Quantity)
                {
                    throw new InvalidOperationException(
                        "Недостаточно товара на складе");
                }

                basketItem.Quantity++;

                _db.Baskets.Update(basketItem);
            }

            await _db.SaveAsync();
        }

        /// <summary>
        /// Очистка корзины
        /// </summary>
        public async Task ClearBasketAsync(int buyerId)
        {
            var items = await _db.Baskets.FindAsync(
                item => item.BuyerId == buyerId);

            foreach (var item in items)
            {
                _db.Baskets.Delete(item);
            }

            await _db.SaveAsync();
        }

        // Получение корзины
        public async Task<List<BasketItemDTO>> GetBasketAsync(int buyerId)
        {
            var items = await _db.Baskets.FindAsync(buyer => buyer.BuyerId == buyerId);

            
            return items.Select(item => new BasketItemDTO
            {
                BasketId = item.BasketId,

                ClothesId = item.ClothesParams.ClothesId,

                ClothesParamsId = item.ClothesParamsId,

                CategoryId =
                    item.ClothesParams.Clothes.CategoryId,

                ParentCategoryId =
                    item.ClothesParams.Clothes.Category
                        .ParentCategoryId,

                CategoryName =
                    item.ClothesParams.Clothes.Category.Name,

                Name = item.ClothesParams.Clothes.Name,

                Brand = item.ClothesParams.Clothes.Brand,

                ImagePath = item.ClothesParams.Clothes.Photo,

                Price = item.ClothesParams.Price,

                Color = item.ClothesParams.Color,

                Size = item.ClothesParams.Size,

                Quantity = item.Quantity,

                StockQuantity = item.ClothesParams.Quantity

            }).ToList();
        }

        /// <summary>
        /// Удаление товара из корзины
        /// </summary>
        public async Task RemoveAsync(int buyerId, int basketId)
        {
            var basketItem = await _db.Baskets
                .FirstOrDefaultAsync(item =>
                    item.BasketId == basketId &&
                    item.BuyerId == buyerId);

            if (basketItem == null)
            {
                throw new InvalidOperationException(
                    "Товар не найден в корзине");
            }

            _db.Baskets.Delete(basketItem);

            await _db.SaveAsync();
        }

        /// <summary>
        /// Добавление товара в корзину
        /// </summary>
        public async Task UpdateQuantityAsync(int buyerId, int basketId, int quantity)
        {
            if (quantity < 1)
            {
                throw new ArgumentException(
                    "Количество должно быть больше нуля");
            }

            var basketItem = await _db.Baskets
                .FirstOrDefaultAsync(item =>
                    item.BasketId == basketId &&
                    item.BuyerId == buyerId);

            if (basketItem == null)
            {
                throw new InvalidOperationException(
                    "Товар не найден в корзине");
            }

            if (quantity > basketItem.ClothesParams.Quantity)
            {
                throw new InvalidOperationException(
                    "Недостаточно товара на складе");
            }

            basketItem.Quantity = quantity;

            _db.Baskets.Update(basketItem);

            await _db.SaveAsync();
        }
    }
}
