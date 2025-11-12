using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Cecs475.BoardGames.Chess.AvaloniaView
{
    public class SquareColorConverter : IMultiValueConverter
    {
        public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Count < 2)
                return Brushes.White;

            int row = System.Convert.ToInt32(values[0]);
            int col = System.Convert.ToInt32(values[1]);

            // Alternate light/dark squares
            bool isDark = (row + col) % 2 == 1;
            return isDark ? Brushes.SaddleBrown : Brushes.BurlyWood;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
