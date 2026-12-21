using System.Globalization;

namespace RedRiver.Entertainment.Web.Site;

public static class ViewDates
{
    public static string Short(DateTime value) => value.ToString("dd'/'MM'/'yyyy", CultureInfo.InvariantCulture);
}
