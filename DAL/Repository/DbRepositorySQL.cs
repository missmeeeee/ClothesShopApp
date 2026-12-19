using DAL.Data;
using Domain.Entities;
using Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class DbRepositorySQL : IDbRepository
    {
        private AppDbContext _db;

        #region Репозитории

        private UserRepositorySQL? _userRepositorySQL;

        private BuyerRepositorySQL? _buyerRepositorySQL;

        private WorkerRepositorySQL? _workerRepositorySQL;

        private AdministratorRepositorySQL? _administratorRepositorySQL;

        private CategoryRepositorySQL? _categoryRepositorySQL;

        private ClothesRepositorySQL? _clothesRepositorySQL;

        private ClothesParamsRepositorySQL? _clothesParamsRepositorySQL;

        private DiscountCouponRepositorySQL? _discountCouponRepositorySQL;

        private BasketRepositorySQL? _basketRepositorySQL;

        private WishListRepositorySQL? _wishlistRepositorySQL;

        private OrderRepositorySQL? _orderRepositorySQL;

        private OrderItemRepositorySQL? _orderItemRepositorySQL;

        #endregion

        // Конструктор
        public DbRepositorySQL(AppDbContext db) { _db = db; }

        #region Пользователи

        public IRepository<User> Users
        {
            get
            {
                if (_userRepositorySQL == null)
                {
                    _userRepositorySQL =
                        new UserRepositorySQL(_db);
                }

                return _userRepositorySQL;
            }
        }

        public IRepository<Buyer> Buyers
        {
            get
            {
                if (_buyerRepositorySQL == null)
                {
                    _buyerRepositorySQL =
                        new BuyerRepositorySQL(_db);
                }

                return _buyerRepositorySQL;
            }
        }

        public IRepository<Worker> Workers
        {
            get
            {
                if (_workerRepositorySQL == null)
                {
                    _workerRepositorySQL =
                        new WorkerRepositorySQL(_db);
                }

                return _workerRepositorySQL;
            }
        }

        public IRepository<Administrator> Administrators
        {
            get
            {
                if (_administratorRepositorySQL == null)
                {
                    _administratorRepositorySQL =
                        new AdministratorRepositorySQL(_db);
                }

                return _administratorRepositorySQL;
            }
        }

        #endregion


        #region Каталог

        public IRepository<Category> Categories
        {
            get
            {
                if (_categoryRepositorySQL == null)
                {
                    _categoryRepositorySQL =
                        new CategoryRepositorySQL(_db);
                }

                return _categoryRepositorySQL;
            }
        }

        public IRepository<Clothe> Clothes
        {
            get
            {
                if (_clothesRepositorySQL == null)
                {
                    _clothesRepositorySQL =
                        new ClothesRepositorySQL(_db);
                }

                return _clothesRepositorySQL;
            }
        }

        public IRepository<ClothesParam> ClothesParams
        {
            get
            {
                if (_clothesParamsRepositorySQL == null)
                {
                    _clothesParamsRepositorySQL =
                        new ClothesParamsRepositorySQL(_db);
                }

                return _clothesParamsRepositorySQL;
            }
        }

        #endregion


        #region Промокоды

        public IRepository<DiscountCoupon> DiscountCoupons
        {
            get
            {
                if (_discountCouponRepositorySQL == null)
                {
                    _discountCouponRepositorySQL =
                        new DiscountCouponRepositorySQL(_db);
                }

                return _discountCouponRepositorySQL;
            }
        }

        #endregion


        #region Корзина и избранное

        public IRepository<BasketsClothe> Baskets
        {
            get
            {
                if (_basketRepositorySQL == null)
                {
                    _basketRepositorySQL =
                        new BasketRepositorySQL(_db);
                }

                return _basketRepositorySQL;
            }
        }

        public IRepository<WishlistClothe> Wishlists
        {
            get
            {
                if (_wishlistRepositorySQL == null)
                {
                    _wishlistRepositorySQL =
                        new WishListRepositorySQL(_db);
                }

                return _wishlistRepositorySQL;
            }
        }

        #endregion


        #region Заказы

        public IRepository<Order> Orders
        {
            get
            {
                if (_orderRepositorySQL == null)
                {
                    _orderRepositorySQL =
                        new OrderRepositorySQL(_db);
                }

                return _orderRepositorySQL;
            }
        }

        public IRepository<OrderItem> OrderItems
        {
            get
            {
                if (_orderItemRepositorySQL == null)
                {
                    _orderItemRepositorySQL =
                        new OrderItemRepositorySQL(_db);
                }

                return _orderItemRepositorySQL;
            }
        }

        #endregion


        #region Сохранение

        public async Task<int> SaveAsync()
        {
            return await _db.SaveChangesAsync();
        }

        #endregion
    }
}
