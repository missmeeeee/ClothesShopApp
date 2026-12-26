using Interfaces.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.Services
{
    public interface ICatalogService
    {
        /// <summary>
        /// Получение категорий и подкатегорий
        /// </summary>
        Task<List<CategoryDTO>> GetCategoriesAsync(int? parentCategoryId = null);

        /// <summary>
        /// Получение товаров выбранной категории
        /// </summary>
        Task<List<ProductDTO>> GetProductsAsync(int categoryId, string? gender = null);

        /// <summary>
        /// Поиск товаров
        /// </summary>
        Task<List<ProductDTO>> SearchProductsAsync(string searchText, string? gender = null);

        /// <summary>
        /// Получение подробной информации о товаре
        /// </summary>
        Task<ProductDetailsDTO> GetProductDetailsAsync(int clothesId);
    }
}
