using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace A5._1_PlantillaDatosComida.Converters
{
    public class TipoToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string tipo) return null;

            string fileName = tipo switch
            {
                "China" => "china.png",
                "Mexicana" => "mexico.png",
                "Americana" => "usa.png",
                _ => "default_cuisine.png"
            };

            try
            {
                return new BitmapImage(new Uri($"pack://application:,,,/Asset/{fileName}", UriKind.Absolute));
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}