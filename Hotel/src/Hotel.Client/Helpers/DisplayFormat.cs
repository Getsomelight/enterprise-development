using System.Globalization;
using Hotel.Domain.Shared.Enums;

namespace Hotel.Client.Helpers;

public static class DisplayFormat
{
    private static readonly CultureInfo _russianCulture = CultureInfo.GetCultureInfo("ru-RU");

    public static string Category(RoomCategory category) => category switch
    {
        RoomCategory.Economy => "Эконом",
        RoomCategory.Standard => "Стандарт",
        RoomCategory.Luxury => "Люкс",
        RoomCategory.Apartment => "Апартаменты",
        _ => category.ToString()
    };

    public static string Date(DateTime value) => value.ToString("dd.MM.yyyy", _russianCulture);

    public static string Money(decimal value) => value.ToString("N2", _russianCulture) + " ₽";
}
