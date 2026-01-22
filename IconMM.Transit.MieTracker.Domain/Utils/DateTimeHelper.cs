namespace IconMM.Transit.MieTracker.Domain.Utils;

public static class DateTimeHelper
{
    public static DateTime ToLocalSafe(this DateTime dt, string tzId = "Europe/Madrid")
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(tzId);

        return dt.Kind switch
        {
            DateTimeKind.Utc => TimeZoneInfo.ConvertTimeFromUtc(dt, tz), // desplaza
            DateTimeKind.Local => dt, // ya es local
            DateTimeKind.Unspecified => DateTime.SpecifyKind(dt, DateTimeKind.Local), // no desplaza, solo marca
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}