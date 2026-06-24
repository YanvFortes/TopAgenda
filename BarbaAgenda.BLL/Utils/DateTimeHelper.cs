namespace BarbaAgenda.BLL.Utils;

public static class DateTimeHelper
{
    private static readonly TimeZoneInfo BrasilTz =
        TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public static DateTime ToUtc(DateTime date)
    {
        if (date.Kind == DateTimeKind.Utc)
            return date;

        var unspecified = DateTime.SpecifyKind(date, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(unspecified, BrasilTz);
    }

    public static DateTime ToBrasil(DateTime date)
    {
        var utc = date.Kind == DateTimeKind.Utc
            ? date
            : DateTime.SpecifyKind(date, DateTimeKind.Utc);

        return TimeZoneInfo.ConvertTimeFromUtc(utc, BrasilTz);
    }
}