using System.Globalization;

namespace DocumentManagemenet.Core.Common.Helper;

public static class DateTimeHelper
{
    public static DateTime? ToDateTime(this long numberDate)
    {
        DateTime result;
        if (numberDate == 0)
            return null;

        if (DateTime.TryParseExact(numberDate.ToString(), new[] { "ddMMyyyyHHmmss", "ddMMyyyyHHmm" }, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out result))
            return result;
        return null;
    }
    public static string ToLongDate(this DateTime dt)
    {
        var dateStr = dt.Day + "." + dt.Month + "." + dt.Year + " " + dt.Hour + ":" + dt.Minute + ":" + dt.Second;
        return dateStr.ToString();
    }
    public static string ToShortDate(this DateTime dt)
    {
        var dateStr = dt.Day + "." + dt.Month + "." + dt.Year;
        return dateStr.ToString();
    }
    public static string ToShortDate(this DateOnly dto)
    {
        var dateStr = dto.Day + "." + dto.Month + "." + dto.Year;
        return dateStr.ToString();
    }
    public static DateOnly NowDateOnly()
    {
        var date = DateTime.Now;
        return new DateOnly(date.Year, date.Month, date.Day);
    }
    public static TimeOnly NowTimeOnly()
    {
        var date = DateTime.Now;
        return new TimeOnly(date.Hour, date.Minute);
    }
    public static DateTime CreateDate(DateOnly parmDate, TimeOnly parmTime)
    {
        return new DateTime(parmDate.Year, parmDate.Month, parmDate.Day, parmTime.Hour, parmTime.Minute, parmTime.Second);
    }
    public static TimeOnly GetTimeOnly(this DateTime request)
    {
        return new TimeOnly(request.Hour, request.Minute, request.Second);
    }
    public static TimeOnly? ToTimeOnly(this string request)
    {
        try
        {
            IFormatProvider provider = new CultureInfo("tr-TR");
            return TimeOnly.Parse(request, provider);
        }
        catch (Exception ex)
        {
            return null;
        }
    }
    public static TimeOnly ToTimeOnly(this double totalHours)
    {
        // Saatin tam sayı kısmını al
        int hours = (int)totalHours;

        // Dakikanın kalan kısmını hesapla
        double fractionalPart = totalHours - hours;
        int minutes = (int)(fractionalPart * 60);

        // TimeOnly yapısını oluştur
        TimeOnly time = new TimeOnly(hours, minutes);
        return time;
    }
    public static decimal GetDateDiff(DateTime endDate, DateTime startDate)
    {
        try
        {
            TimeSpan difference = endDate - startDate;
            var result = (decimal)difference.TotalMinutes / 60;
            return result;
        }
        catch
        {
            return 0;
        }
    }
    public static int GetTotalHours(this DateTime parmDate)
    {
        var ts = DateTime.UtcNow - parmDate.ToUniversalTime();
        return (int)ts.TotalHours;
    }
    public static double GetTotalHours(this TimeSpan totalTime)
    {
        // Toplam sürenin saat ve dakika değerlerini al
        int totalHours = (int)totalTime.TotalHours;
        int remainingMinutes = totalTime.Minutes;
        // Dakikaları saat cinsine dönüştür ve saatlerle birleştir
        var totalDecimalHours = totalHours + (float)remainingMinutes / 60;
        return double.Round(totalDecimalHours, 2);
    }
    public static double GetTotalHours(this TimeOnly? time)
    {
        if (time is null)
            return 0;
        var totalTime = time.Value.ToTimeSpan();
        // Toplam sürenin saat ve dakika değerlerini al
        int totalHours = (int)totalTime.TotalHours;
        int remainingMinutes = totalTime.Minutes;
        // Dakikaları saat cinsine dönüştür ve saatlerle birleştir
        var totalDecimalHours = totalHours + (float)remainingMinutes / 60;
        return double.Round(totalDecimalHours, 2);
    }
    public static TimeOnly ToTimeOnly(TimeSpan totalTime)
    {
        return new TimeOnly(totalTime.Hours, totalTime.Minutes);
    }
    public static TimeSpan ToTimeSpan(this string time)
    {
        var newTime = time.ToTimeOnly();
        return newTime.Value.ToTimeSpan();
    }
    public static DateTime DateOnlyToDateTime(this DateOnly dateOnly, string time)
    {
        if (dateOnly.IsNullOrEmpty() || time.IsNullOrEmpty())
            return DateTime.MinValue;

        return dateOnly.ToDateTime(TimeOnly.Parse(time), DateTimeKind.Utc);
    }
    public static DateTime DateOnlyToDateTime(this DateOnly dateOnly, TimeOnly time)
    {
        if (dateOnly.IsNullOrEmpty() || time.IsNullOrEmpty())
            return DateTime.MinValue;

        return dateOnly.ToDateTime(time, DateTimeKind.Utc);
    }
    public static double GetTotalHoursBetweenTimes(TimeOnly startTime, TimeOnly endTime)
    {
        double result = endTime >= startTime
            ? (endTime - startTime).TotalHours
            : (TimeOnly.MaxValue - startTime).TotalHours;
        return Math.Round(result, 2);
    }
    public static bool IsDateWithinRange(DateTime dateToCheck, DateTime startDate, DateTime endDate)
    {
        // Ensure that the start date is earlier than or equal to the end date
        if (startDate > endDate)
            return false;

        // Check if the dateToCheck is within the range (inclusive)
        return dateToCheck >= startDate && dateToCheck <= endDate;
    }
    public static bool IsDateWithinRange(DateOnly dateToCheck, DateOnly startDate, DateOnly endDate)
    {
        // Ensure that the start date is earlier than or equal to the end date
        if (startDate > endDate)
            return false;

        // Check if the dateToCheck is within the range (inclusive)
        return dateToCheck >= startDate && dateToCheck <= endDate;
    }
    public static bool IsTimeWithinRange(this TimeOnly timeToCheck, TimeOnly startTime, TimeOnly endTime)
    {
        bool returnState;
        // Check if the range crosses midnight
        if (startTime >= new TimeOnly(23, 59))
        {
            // Range that crosses midnight
            returnState = startTime >= timeToCheck || timeToCheck <= endTime;
        }
        else if (startTime <= endTime)
        {
            // Normal range
            returnState = timeToCheck >= startTime && timeToCheck <= endTime;
        }
        else
        {
            // Range that crosses midnight
            returnState = startTime >= timeToCheck || timeToCheck <= endTime;
        }
        return returnState;
    }
    public static DateTime GetDateTimeInTimeZone(string timeZone = "Turkey Standard Time")
    {
        TimeZoneInfo turkeyTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        DateTime turkeyDateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, turkeyTimeZone);
        return turkeyDateTime;
    }
    public static DateOnly GetDateOnly(this DateTime request)
    {
        return new DateOnly(request.Year, request.Month, request.Day);
    }
    public static (DateTime StartOfWeek, DateTime EndOfWeek) GetCurrentWeekRange(DateTime? parmDateTime = null)
    {
        DateTime today = parmDateTime.HasValue ? parmDateTime.Value : DateTime.Today;
        int daysSinceMonday = (int)today.DayOfWeek - (int)DayOfWeek.Monday;
        if (daysSinceMonday < 0)
            daysSinceMonday += 7; // Pazar günü olduğunda negatif değer alır, bu yüzden 7 ekliyoruz.

        DateTime startOfWeek = today.AddDays(-daysSinceMonday);
        DateTime endOfWeek = startOfWeek.AddDays(6);

        return (startOfWeek, endOfWeek);
    }
}