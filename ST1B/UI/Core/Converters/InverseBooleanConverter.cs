using System;
using System.Globalization;
using System.Windows.Data;

namespace ST1B.UI.Core.Converters
{
    /// <summary>
    /// Converte um valor booleano para o seu valor oposto (true vira false, false vira true).
    /// </summary>
    public class InverseBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return !boolValue; // Retorna o valor invertido
            }

            // Retorna o valor original ou false se não for um booleano
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return !boolValue; // Converte de volta, invertendo novamente
            }

            return false;
        }
    }
}