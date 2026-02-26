using System;
using System.Globalization;
using System.Windows.Data;
using GestionPesajeQ.Models;

namespace GestionPesajeQ.Converters
{
    public class ShipmentStatusSpanishConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ShipmentStatus status)
            {
                return status switch
                {
                    ShipmentStatus.Created => "Creado",
                    ShipmentStatus.InTransit => "En Tránsito",
                    ShipmentStatus.Delivered => "Entregado",
                    ShipmentStatus.Canceled => "Cancelado",
                    _ => status.ToString()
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
