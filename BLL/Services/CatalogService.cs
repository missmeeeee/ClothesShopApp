using Domain.Entities;
using Interfaces.DTO;
using Interfaces.Repositories;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class CatalogService : ICatalogService
    {
        private readonly IDbRepository _db;

        public CatalogService(IDbRepository db) { _db = db; }

        public async Task<List<CategoryDTO>> GetCategoriesAsync(int? parentCategoryId = null)
        {
            var categories = await _db.Categories.FindAsync(category => category.IsActive && category.ParentCategoryId == parentCategoryId);

            return categories
                .OrderBy(category => category.Name)
                .Select(category => new CategoryDTO
                {
                    CategoryId = category.CategoryId,

                    Name = category.Name,

                    ParentCategoryId = category.ParentCategoryId,

                    HasSubcategories = category.InverseParentCategory.Any(child => child.IsActive)

                }).ToList();
        }

        public async Task<List<ProductDTO>> GetProductsAsync(int categoryId, string? gender = null)
        {
            var products = await _db.Clothes.FindAsync(product =>
            product.IsActive &&
            product.Category.IsActive &&
            product.CategoryId == categoryId &&
            (gender == null || product.Gender == gender));

            return products
                .OrderByDescending(product => product.CreatedAt)
                .Select(MapToProductDTO)
                .ToList();
        }

        public async Task<List<ProductDTO>> SearchProductsAsync(string searchText, string? gender = null)
        {
            if (string.IsNullOrWhiteSpace(searchText)) return new List<ProductDTO>();

            string query = searchText.Trim();

            var products = await _db.Clothes
                .FindAsync(product =>
                product.IsActive &&
                product.Category.IsActive &&

                (gender == null ||
                product.Gender == gender) &&

                (product.Name.Contains(query) ||

                (product.Brand != null &&
                product.Brand.Contains(query)) ||

                product.ClothesParams.Any(param =>
                param.Color.Contains(query)
                && param.Quantity > 0))
                );

            return products
                .OrderByDescending(product => product.CreatedAt)
                .Select(MapToProductDTO)
                .ToList();
        }

        /// <summary>
        /// Преобразование товара в DTO
        /// </summary>
        private static ProductDTO MapToProductDTO(Clothe product)
        {
            var availableParams = product.ClothesParams
                .Where(param => param.Quantity > 0)
                .ToList();

            bool isAvailable = availableParams.Count > 0;

            return new ProductDTO
            {
                ClothesId = product.ClothesId,

                CategoryId = product.CategoryId,

                Name = product.Name,

                Brand = product.Brand,

                Photo = product.Photo,

                Gender = product.Gender,

                CreatedAt = product.CreatedAt,

                IsAvailable = isAvailable,

                MinPrice = isAvailable
                    ? availableParams.Min(param => param.Price)
                    : 0,

                MaxPrice = isAvailable
                    ? availableParams.Max(param => param.Price)
                    : 0
            };
        }

        public async Task<ProductDetailsDTO> GetProductDetailsAsync(int clothesId)
        {
            var product = await _db.Clothes.GetByIdAsync(clothesId);

            if (product == null)
            {
                throw new InvalidOperationException("Товар не найден");
            }

            if (!product.IsActive || !product.Category.IsActive)
            {
                throw new InvalidOperationException("Товар снят с продажи");
            }

            return new ProductDetailsDTO
            {
                ClothesId = product.ClothesId,

                CategoryId = product.CategoryId,

                CategoryName = product.Category.Name,

                Name = product.Name,

                Brand = product.Brand,

                Description = product.Description,

                Photo = product.Photo,

                Gender = product.Gender,

                Variants = product.ClothesParams
            .Select(param => new ProductVariantDTO
            {
                ClothesParamsId = param.ClothesParamsId,

                Size = param.Size,

                Color = param.Color,

                Price = param.Price,

                Quantity = param.Quantity
            })
            .ToList()
            };
            
        }
    }
}
