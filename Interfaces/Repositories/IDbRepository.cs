using Domain.Entities;

namespace Interfaces.Repositories
{
    public interface IDbRepository
    {
        #region Пользователи

        IRepository<User> Users { get; }
        IRepository<Buyer> Buyers { get; }
        IRepository<Worker> Workers { get; }
        IRepository<Administrator> Administrators { get; }

        #endregion

        #region Каталог

        IRepository<Category> Categories { get; }
        IRepository<Clothe> Clothes { get; }
        IRepository<ClothesParam> ClothesParams { get; }

        #endregion

        #region Промокоды

        IRepository<DiscountCoupon> DiscountCoupons { get; }

        #endregion Корзина и Виш-лист

        IRepository<BasketsClothe> Baskets { get; }
        IRepository<WishlistClothe> Wishlists { get; }

        #region Заказы

        IRepository<Order> Orders { get; }
        IRepository<OrderItem> OrderItems { get; }

        #endregion

        #region Сохранение

        Task<int> SaveAsync();

        #endregion
    }
}
