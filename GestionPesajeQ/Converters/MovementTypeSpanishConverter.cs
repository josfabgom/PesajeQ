using System;
using System.Globalization;
using System.Windows.Data;
using GestionPesajeQ.Models;

namespace GestionPesajeQ.Converters
{
    public class MovementTypeSpanishConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MovementType type)
            {
                return type switch
                {
                    MovementType.Entry => "Ingreso",
                    MovementType.Exit => "Egreso",
                    MovementType.TransferIn => "Entrada Transf.",
                    MovementType.TransferOut => "Salida Transf.",
                    MovementType.Adjustment => "Ajuste Manual",
                    _ => type.ToString()
                };
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
