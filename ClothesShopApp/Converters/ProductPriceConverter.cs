using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace ClothesShopApp.Converters
{
    public class ProductPriceConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 3) return "";

            if (values[0] is not decimal minPrice ||
                values[1] is not decimal maxPrice ||
                values[2] is not bool isAvailable)
            {
                return "";
            }

            if (!isAvailable) return "Нет в наличии";

            string price = minPrice.ToString("N0", culture);

            if (minPrice != maxPrice) { return $"от {price} ₽"; }

            return $"{price} ₽";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
