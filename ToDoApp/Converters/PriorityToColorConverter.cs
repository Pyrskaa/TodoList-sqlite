using System.Globalization;
using TodoApp.Models;

namespace TodoApp.Converters
{
    public class PriorityToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Priority priority)
            {
                return priority switch
                {
                    Priority.Low => Color.FromArgb("#E8F5E8"),
                    Priority.Medium => Color.FromArgb("#FFF3CD"),
                    Priority.High => Color.FromArgb("#F8D7DA"),
                    _ => Colors.Transparent
                };
            }
            return Colors.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
