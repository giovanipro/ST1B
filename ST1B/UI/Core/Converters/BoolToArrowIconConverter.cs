using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using FontAwesome.Sharp;

namespace ST1B.UI.Core.Converters
{
    // Converte bool → seta (ArrowUp / ArrowDown)
    public class BoolToArrowIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? IconChar.ArrowDown : IconChar.ArrowUp;

            return IconChar.ArrowDown;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Converte bool → cor da seta
    public class BoolToArrowColorConverter : IValueConverter
    {
        public SolidColorBrush ActiveColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#007ACC")); // AccentPrimary
        public SolidColorBrush InactiveColor { get; set; } = new SolidColorBrush(Colors.Gray);

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b)
                return b ? ActiveColor : ActiveColor; // Se quiser diferenciar, pode inverter

            return InactiveColor;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}